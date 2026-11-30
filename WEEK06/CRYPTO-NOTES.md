# Week 6 — Crypto Notes

Written answers for the reading and concept tasks: Day 1 (6.2, 6.3), Day 3
(6.7–6.9) and Day 5 (6.13, 6.14). The matching code is in
`SecureFileVault.Core`, and `dotnet run --project SecureFileVault -- demo all`
prints the evidence for each task.

---

## Day 1 — Fundamentals

### 6.2 Encoding vs hashing vs encryption

| | Reversible? | Needs a secret? | Output size | Wrong tool when… |
|---|---|---|---|---|
| **Encoding** (Base64) | Yes, by anyone | No | ~4/3 × input | …you want to *hide* anything. It's a change of representation, not security. |
| **Hashing** (SHA-256) | No (one-way) | No | Fixed (32 bytes) | …you need the data back, or you're storing passwords (a fast hash is brute-forceable, so use PBKDF2). |
| **Encryption** (AES) | Yes, only with the key | Yes | ≈ input (+ IV/tag) | …you only need an integrity check or a fingerprint. |

> One line: **encoding changes the format, hashing fingerprints the data,
> encryption hides it behind a key.**

### 6.3 Block cipher modes: ECB vs CBC vs CTR vs GCM

- **ECB** encrypts each 16-byte block independently with the same key. It is
  **deterministic per block**: identical plaintext blocks give identical
  ciphertext blocks, so patterns leak (the well-known "ECB penguin" image).
  It provides no integrity. Never use it.
- **CBC** XORs each block with the previous ciphertext block, starting from
  a random IV. Identical blocks no longer look identical. It gives
  confidentiality only, needs padding (which is where the padding-oracle
  attack comes from), and has **no tamper detection**.
- **CTR** turns AES into a stream cipher: it encrypts nonce‖counter and XORs
  the result with the plaintext. No padding is needed and it parallelises
  well. It gives confidentiality only, and reusing a nonce is catastrophic
  because it reuses the keystream.
- **GCM** is CTR plus a GHASH authentication tag. It is **authenticated
  encryption**: confidentiality *and* integrity in one step, and any change
  to the ciphertext, the tag or the associated data makes decryption fail.
  It is the mode the vault uses.

Padding-oracle idea: if a server tells you (by error message *or* timing)
whether a CBC ciphertext had valid padding, an attacker can flip bytes and
use those yes/no answers to decrypt the whole message without the key. GCM
removes the problem because it checks the tag before doing anything else.

Block vs stream ciphers: a block cipher (AES) transforms fixed 16-byte
blocks, and a *mode* decides how blocks chain together. A stream cipher
(ChaCha20, or AES in CTR/GCM) XORs the plaintext with a keystream, so there
is no padding and the output is the same length as the input.

---

## Day 3 — Authenticated encryption & key derivation

### 6.7 PBKDF2: why the salt and the iterations

- **Salt** (16 random bytes, stored in the clear): the same password gives a
  different key each time, which defeats precomputed rainbow tables and hides
  the fact that two users share a password.
- **Iterations** (600,000 by default, never below 100,000): each guess costs
  600k HMAC-SHA256 rounds. That is a fraction of a second once for the real
  user, but it multiplies an attacker's cost by the same factor for every
  guess. The count is stored with the output, so it can be raised later.
- Same password + same salt + same iterations gives the same key (that's
  determinism, which is how decryption works). A different salt gives a
  completely different key.

### 6.8 AES-GCM layout

`salt (16) ‖ nonce (12) ‖ tag (16) ‖ ciphertext`. A fresh random nonce is
used for every message, and it **must never repeat under the same key**:
nonce reuse in GCM leaks the XOR of the two plaintexts and lets an attacker
forge tags.

### 6.9 Tamper: GCM vs CBC

| Change one byte of… | AES-CBC (6.6) | AES-GCM (6.9) |
|---|---|---|
| Ciphertext | Usually a padding error, *sometimes silent garbage* | `AuthenticationTagMismatchException`, always |
| Wrong key | Usually a padding error, ~1/256 silent garbage | `AuthenticationTagMismatchException`, always |
| Tag | (no tag exists) | `AuthenticationTagMismatchException` |

CBC's "error" is an accident of padding, not an integrity check. GCM
verifies the tag **before** releasing any plaintext, so a tampered message
is rejected and never decrypted into garbage.

### The vault's streaming format

`AesGcm` is one-shot, so `GcmStreamVault` splits files into 64 KB chunks
and seals each chunk separately:

```
Header (41 B): "SFV1" | version | iterations | chunkSize | salt(16) | baseNonce(12)
Chunk record : isFinal(1) | length(4) | tag(16) | ciphertext(length)
nonce_i      = baseNonce XOR i
AAD_i        = header ‖ i ‖ isFinal
```

Putting the header, the chunk index and the final flag in the authenticated
data means an attacker can't edit the header, reorder or swap chunks,
truncate the file (dropping the final chunk), or append data without a tag
failing. The tests cover each of these. Decryption writes to `*.partial`
and deletes it on failure, so tampered input never leaves partial
plaintext on disk.

---

## Day 5 — Asymmetric & auth fundamentals

### 6.13 RSA (concept)

- **Encrypt with the recipient's public key → only their private key
  decrypts.** **Sign with your private key → anyone verifies with your
  public key.**
- RSA-2048 with OAEP-SHA256 can encrypt at most **190 bytes**
  (256 − 2×32 − 2). RSA can't do bulk data, and it's roughly 1000× slower
  than AES.
- **Hybrid RSA+AES**: generate a random AES key, encrypt the data with AES,
  and encrypt only the 32-byte AES key with RSA. TLS follows the same idea:
  public-key crypto (today, ECDHE key agreement authenticated by an RSA or
  ECDSA certificate signature) establishes a shared symmetric key, and AES-GCM
  or ChaCha20 carries the traffic.

### 6.14 Authentication vs authorization

**Authentication** answers *who are you?* by proving an identity. Example:
`POST /api/auth/login` checks asha's password against her stored PBKDF2
hash. If it matches, the server knows the caller is asha and issues a token
saying so. Failing this gives **401 Unauthorized** (the name is
historical; it really means "unauthenticated").

**Authorization** answers *what may you do?*, given who you are. Example:
asha's token is valid, but `PUT /api/students/1/score` is
`[Authorize(Roles = "Teacher")]`. She is authenticated, but not allowed to
do this, so she gets **403 Forbidden**. meera, a Teacher, gets **200**. Both
checks run on the server on every request. Hiding the "edit score" button
in a UI would protect nothing.

### 6.14 Session/cookie vs token

**Session + cookie (stateful)**: after login the server creates a session
record (in memory, Redis or a database) and sends back only a random session
ID in an `HttpOnly` cookie. The browser sends that cookie automatically on
every request, and the server looks the session up. Example: a classic
ASP.NET MVC site. Logout or revocation is instant (delete the session), but
the server must store sessions, and cookies need CSRF protection.

**Token (stateless)**: after login the server returns a signed token (a JWT)
that itself carries the claims (`sub=asha`, `role=Student`, `exp=…`). The
client sends it in an `Authorization: Bearer …` header, and any server
holding the signing key can validate it with no lookup. Example: this
week's `SecureLoginApi`. It scales well and suits APIs and mobile clients,
but a token stays valid until it expires (so keep lifetimes short), and
it's only *signed*, not encrypted, so it must never contain secrets. Editing
the role inside the token breaks the signature, so the server rejects it
with 401 (`StudentEditingTheirOwnRoleClaim_Gets401`).
