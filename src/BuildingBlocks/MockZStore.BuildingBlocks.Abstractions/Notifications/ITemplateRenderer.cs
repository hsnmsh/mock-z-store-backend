using MockZStore.BuildingBlocks.Abstractions.Models;

namespace MockZStore.BuildingBlocks.Abstractions.Notifications
{
    public interface ITemplateRenderer
    {
        Task<string> RenderTemplateAsync<TModel>(string templateName, TModel model);

        Task<string> RenderTemplateAsync(string templateName, BaseViewModel model);

    }
}
