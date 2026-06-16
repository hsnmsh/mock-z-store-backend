using MockZStore.BuildingBlocks.Abstractions.Models;
using MockZStore.BuildingBlocks.Abstractions.Notifications;
using Razor.Templating.Core;

namespace MockZStore.BuildingBlocks.Notifications.TemplateRenders
{
    public class HtmlTemplateRenderer : ITemplateRenderer
    {
        
        public Task<string> RenderTemplateAsync<TModel>(string templateName, TModel model)
        {
            return RazorTemplateEngine.RenderAsync(templateName, model ?? throw new ArgumentNullException(nameof(TModel)));
        }

        public Task<string> RenderTemplateAsync(string templateName, BaseViewModel model)
        {
            return RazorTemplateEngine.RenderAsync(templateName, model ?? throw new ArgumentNullException(nameof(BaseViewModel)));
        }
    }
}
