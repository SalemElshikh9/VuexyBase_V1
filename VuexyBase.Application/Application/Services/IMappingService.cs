using VuexyBase.Domain.Enums.Shortcuts;

namespace VuexyBase.Application.Application.Services
{
    public interface IMappingService
    {
        string GetUrl(ControllerNames controller, ActionNames action, int? id = null);
        string GetUrl(int controllerValue, int actionValue, int? id = null);
        string GetIcon(ControllerNames controller, ActionNames action);
        string GetTitle(ControllerNames controller, ActionNames action);
        string GetDescription(ControllerNames controller, ActionNames action);
        List<(ControllerNames Controller, ActionNames Action)> GetAvailableShortcuts();
    }
}
