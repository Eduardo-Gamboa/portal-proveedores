using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RazorLight;
using SupplierPortal.Abstractions.Models;

namespace SupplierPortal.Email.Services
{
    public class TemplateRendererService
    {
        private readonly RazorLightEngine _razorEngine;
        public TemplateRendererService()
        {
            var templatesPath = Path.Combine(Directory.GetCurrentDirectory(), "EmailTemplates");

            if (!Directory.Exists(templatesPath))
            {
                throw new DirectoryNotFoundException($"El directorio de plantillas no se encontró: {templatesPath}");
            }

            _razorEngine = new RazorLightEngineBuilder()
            .UseFileSystemProject(templatesPath) // Ruta donde están las plantillas
            .UseMemoryCachingProvider()
            .Build();
        }

        public async Task<string> RenderViewToStringAsync<TModel>(string viewName, TModel model)
        {
            string templatePath = $"{viewName}.cshtml";
            return await _razorEngine.CompileRenderAsync(templatePath, model);
        }
        public async Task<string> RenderViewToStringAsync<TModel>(TModel model)
        {
            Type type = typeof(TModel);
            string templatePath = $"{type.Name.Replace("Model", "")}.cshtml";
            return await _razorEngine.CompileRenderAsync(templatePath, model);
        }
    }
}
