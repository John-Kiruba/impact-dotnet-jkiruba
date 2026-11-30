using StudentConsoleApp.Services;
using StudentConsoleApp.Views;

namespace StudentConsoleApp.Controllers;

// Orchestration only, mirroring StudentController: menu -> service -> view.
public class TeacherController
{
    private readonly ITeacherService _service;
    private readonly TeacherView _view;
    private readonly TransactionLog _transactionLog;

    public TeacherController(ITeacherService service, TeacherView view, TransactionLog transactionLog)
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
                    _view.PrintTeachers(_service.GetAll());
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
        var teacher = _view.PromptForTeacher();
        var result = _service.AddTeacher(teacher);
        _view.ShowMessage(result.Success
            ? $"Added teacher {result.Data!.Id}."
            : $"Could not add teacher: {result.Error}");
    }

    private void HandleUpdate()
    {
        var id = _view.PromptForId();
        if (_service.GetById(id) is null)
        {
            _view.ShowMessage($"No teacher with id {id}.");
            return;
        }

        var updated = _view.PromptForTeacher();
        updated.Id = id;
        var result = _service.UpdateTeacher(updated);
        _view.ShowMessage(result.Success ? "Teacher updated." : $"Could not update teacher: {result.Error}");
    }

    private void HandleDelete()
    {
        var id = _view.PromptForId();
        var result = _service.DeleteTeacher(id);
        _view.ShowMessage(result.Success ? "Teacher deleted." : $"Could not delete teacher: {result.Error}");
    }
}
