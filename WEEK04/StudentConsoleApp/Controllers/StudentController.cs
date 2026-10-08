using StudentConsoleApp.Services;
using StudentConsoleApp.Views;

namespace StudentConsoleApp.Controllers;

// Orchestration only: reads the menu choice, calls the service, and hands
// the result to the view. It never formats output and never touches the
// repository or list directly.
public class StudentController
{
    private readonly IStudentService _service;
    private readonly StudentView _view;
    private readonly TransactionLog _transactionLog;

    public StudentController(IStudentService service, StudentView view, TransactionLog transactionLog)
    {
        _service = service;
        _view = view;
        _transactionLog = transactionLog;
    }

    public void Run()
    {
        var running = true;
        while (running)
        {
            switch (_view.ShowMenu())
            {
                case 1:
                    _view.PrintStudents(_service.GetAll());
                    break;
                case 2:
                    HandleAdd();
                    break;
                case 3:
                    HandleUpdate();
                    break;
                case 4:
                    HandleDelete();
                    break;
                case 5:
                    _view.PrintTransactionLog(_transactionLog.Entries);
                    break;
                case 0:
                    running = false;
                    break;
                default:
                    _view.ShowMessage("Unrecognized option.");
                    break;
            }
        }
    }

    private void HandleAdd()
    {
        try
        {
            var student = _view.PromptForStudent();
            var result = _service.AddStudent(student);
            _view.ShowMessage(result.Success
                ? $"Added student {result.Data!.Id}."
                : $"Could not add student: {result.Error}");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            _view.ShowMessage($"Could not add student: {ex.Message}");
        }
    }

    private void HandleUpdate()
    {
        var id = _view.PromptForId();
        if (_service.GetById(id) is null)
        {
            _view.ShowMessage($"No student with id {id}.");
            return;
        }

        try
        {
            var updated = _view.PromptForStudent();
            updated.Id = id;
            var result = _service.UpdateStudent(updated);
            _view.ShowMessage(result.Success ? "Student updated." : $"Could not update student: {result.Error}");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            _view.ShowMessage($"Could not update student: {ex.Message}");
        }
    }

    private void HandleDelete()
    {
        var id = _view.PromptForId();
        var result = _service.DeleteStudent(id);
        _view.ShowMessage(result.Success ? "Student deleted." : $"Could not delete student: {result.Error}");
    }
}
