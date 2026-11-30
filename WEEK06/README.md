# Week 6 — File Handling, Encryption & Hashing, Auth Fundamentals

Local files and in-memory users only: no database. The week's deliverables are
**SecureFileVault**, a console tool (password → PBKDF2 → AES-256-GCM streaming
encrypt/decrypt of 100 MB+ files, with tampering rejected), the **secured-login
slice** (Task 6.15), [`CRYPTO-NOTES.md`](CRYPTO-NOTES.md) and an xUnit test
project.

```
WEEK06/
  WEEK06.sln
  CRYPTO-NOTES.md            Day 1/3/5 write-ups (6.2, 6.3, 6.7-6.9, 6.13, 6.14)
  SecureFileVault.Core/      all crypto + file logic (tested, no console I/O)
    Files/          FileOperations       - 6.1 FileStream I/O, 4 KB chunked read/copy
    Fundamentals/   EncodingVsHashing    - 6.2 Base64 vs SHA-256
    Crypto/         AesCbcCipher         - 6.4-6.6 AES-256-CBC via CryptoStream
                    KeyDerivation        - 6.7 PBKDF2 (Rfc2898DeriveBytes, SHA-256)
                    AesGcmCipher         - 6.8/6.9 salt||nonce||tag||ciphertext
                    Digests              - 6.10/6.11 SHA-256/512, HMAC, FixedTimeEquals
                    CbcFileStreamer      - 6.12 FileStream -> CryptoStream streaming
                    GcmStreamVault       - the vault: chunked, authenticated AES-GCM
                    RsaOaepDemo          - 6.13 RSA-2048 OAEP (concept)
    Passwords/      PasswordHasher       - PBKDF2 password storage (reused by 6.15)
  SecureFileVault/           console front end (CLI + per-task demos)
  SecureLoginApi/            6.15 minimal auth: login -> JWT with role -> [Authorize(Roles)]
    Controllers/ Models/ Dtos/ Services/   SecureLoginApi.http
  Week06.Tests/              xUnit + Moq + WebApplicationFactory
    Core/  vault, KDF, GCM, CBC, digests, files, RSA, password hasher
    Api/   AuthService, JwtTokenService, end-to-end 401/403/200
```

## Run it

```bash
dotnet build WEEK06.sln
dotnet test  WEEK06.sln

# Every task demo (6.1-6.13) with its "Done when" evidence
dotnet run --project SecureFileVault -- demo all
dotnet run --project SecureFileVault -- demo 6.9      # just one

# Deliverable evidence: 100 MB+ encrypt/decrypt identical + 1-bit tamper rejected
dotnet run --project SecureFileVault -c Release -- selftest 120

# Manual use (prompts for the password without echoing it)
dotnet run --project SecureFileVault -- generate big.bin 120
dotnet run --project SecureFileVault -- encrypt  big.bin big.vault
dotnet run --project SecureFileVault -- decrypt  big.vault big.out
dotnet run --project SecureFileVault -- compare  big.bin big.out
dotnet run --project SecureFileVault -- tamper   big.vault        # flip one bit, then decrypt again -> REJECTED

# Login slice
dotnet run --project SecureLoginApi --launch-profile http   # Swagger: http://localhost:5280/swagger
```

### Sample `selftest` output

```
1. Generate 120 MB of random data ... done in 0.2s
2. Encrypt (PBKDF2 600k -> AES-256-GCM, 64 KB chunks) ... done in 0.4s
3. Decrypt + verify every chunk tag ... done in 0.3s
   original : ...plain.bin (125,829,120 bytes)
   vault    : ...plain.bin.vault (125,869,481 bytes)
   restored : ...restored.bin (125,829,120 bytes)
4. SHA-256(original) == SHA-256(restored): YES - byte-identical
   peak working set: 32 MB for a 120 MB file (never loaded whole)
5. Flip ONE bit in the middle of the vault file and decrypt again:
   REJECTED as expected: AuthenticationTagMismatchException
   partial output left behind: False
```

## Task map

| Task | Where | Evidence |
|---|---|---|
| 6.1 FileStream I/O, 4 KB chunks | `FileOperations` | `demo 6.1`; `ChunkedCopy_ReproducesFileByteForByte`; no `ReadAllBytes` in the code |
| 6.2 Encode vs hash vs encrypt | `EncodingVsHashing` + CRYPTO-NOTES | `demo 6.2` |
| 6.3 ECB/CBC/CTR/GCM note | CRYPTO-NOTES | — |
| 6.4 AES-256-CBC round trip | `AesCbcCipher` | `demo 6.4` |
| 6.5 IV rule | `AesCbcCipher` | `SamePlaintextTwice_GivesDifferentCiphertext_BothDecrypt` |
| 6.6 Wrong key under CBC | `AesCbcCipher` comment | `demo 6.6`; `WrongKey_NeverYieldsThePlaintext` |
| 6.7 PBKDF2 | `KeyDerivation` | `SamePasswordAndSalt_GiveTheSameKey`, `DifferentSalt_GivesADifferentKey` |
| 6.8 AES-GCM salt‖nonce‖tag‖ct | `AesGcmCipher` | `demo 6.8` |
| 6.9 One-byte tamper rejected | `AesGcmCipher`, `GcmStreamVault` | `demo 6.9`; `SingleByteTamper_IsRejected`, `SingleBitTamper_AnywhereInTheFile_IsRejected` |
| 6.10 SHA-256/512 + HMAC | `Digests` | `demo 6.10`; `Hmac_ChangesWhenTheKeyChanges_ButNotForTheSameKey` |
| 6.11 Constant-time compare | `Digests.DigestsMatch` | `DigestsMatch_ReturnsTheRightBoolean` |
| 6.12 Stream-encrypt 100 MB+ | `CbcFileStreamer` (CryptoStream), `GcmStreamVault` | `demo 6.12`, `selftest 120` |
| 6.13 RSA-OAEP (concept) | `RsaOaepDemo` + CRYPTO-NOTES | `demo 6.13`; `MessageOverTheOaepLimit_IsRejected` |
| 6.14 AuthN vs AuthZ, session vs token | CRYPTO-NOTES | — |
| 6.15 Login → JWT → role check | `SecureLoginApi` | `StudentToken_OnTeacherOnlyWrite_Gets403`, `TeacherToken_OnTeacherOnlyWrite_Gets200`; `SecureLoginApi.http` |

## Secured-login slice (6.15)

- `POST /api/auth/login` verifies the password against the stored
  **PBKDF2 hash** (`PasswordHasher`, the 6.7 code reused). On success it
  returns a signed HMAC-SHA256 JWT carrying `sub` and a `role` claim. A wrong
  password and an unknown user both get the same 401, and an unknown user
  still pays the PBKDF2 cost, so timing doesn't reveal which usernames exist.
- `GET /api/students` needs `[Authorize]`: any valid token gets 200.
- `PUT /api/students/{id}/score` needs `[Authorize(Roles = "Teacher")]`. A
  Student token gets **403** and a Teacher token gets **200**. No token, an
  expired token, or a token whose role was edited gets **401**.
- Middleware order: `UseAuthentication` → `UseAuthorization` → `MapControllers`.
- **Demo users** (local development only) are seeded in
  `SecureLoginApi/appsettings.Development.json` as PBKDF2 hashes. No
  password is stored anywhere in the app.

  | Username | Role | Demo password |
  |---|---|---|
  | `meera` | Teacher | `Teacher#Demo2026` |
  | `asha` | Student | `Student#Demo2026` |

  To add a user, generate a hash with
  `dotnet run --project SecureFileVault -- hash-password`.
- **Signing key**: comes from `Jwt:SigningKey` (base64, ≥ 32 bytes) set
  through user-secrets or the `Jwt__SigningKey` environment variable. It is
  never committed. If it's missing, a random key is generated at startup, so
  tokens stop working after a restart.
- `SecureLoginApi.http` has the whole Student-403 / Teacher-200 sequence,
  ready to run from VS Code / Visual Studio / Rider. Swagger UI has an
  **Authorize** button for pasting a token.

## Test coverage

`dotnet test --collect:"XPlat Code Coverage"` (124 tests). The tests cover
the vault's core logic and the login/verify path. The console front end
(`SecureFileVault/Program.cs`, `Demos/`) is a thin I/O shell over
`SecureFileVault.Core`, just like Week 4's views, so it isn't a coverage target.

| Assembly / class | Line | Branch |
|---|---|---|
| **SecureFileVault.Core** (all classes) | **100%** | **100%** |
| `GcmStreamVault` | 100% | 100% |
| `AesGcmCipher` / `AesCbcCipher` / `KeyDerivation` | 100% | 100% |
| `PasswordHasher` / `Digests` / `FileOperations` | 100% | 100% |
| **SecureLoginApi** | **99%** | 75% |
| `AuthService` / `JwtTokenService` | 100% | 100% |
| `StudentsController` / `AuthController` | 100% | 100% / 67% |

The failure branches are tested, not just the happy paths:

- a one-bit change anywhere in the file (header, flag, length, tag, ciphertext)
- dropped, cut-short, appended, swapped and forged-final chunks
- hostile header values, a wrong password and a non-vault file
- a malformed password hash
- 401 for no token, an expired token and a forged token
- 403 for a Student
