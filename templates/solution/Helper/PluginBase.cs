using System;
using System.Globalization;
using System.ServiceModel;
using Microsoft.Xrm.Sdk;

namespace Contoso.Helper
{
    /// <summary>
    /// Base class for plugins and custom actions. Derived classes override <see cref="Execute(LocalPluginContext)"/>.
    /// </summary>
    public abstract class PluginBase : IPlugin
    {
        /// <summary>
        /// Services available to a single plugin execution.
        /// </summary>
        protected class LocalPluginContext
        {
            /// <summary>
            /// Creates the context from the service provider that Dynamics 365 passes to the plugin.
            /// </summary>
            /// <param name="serviceProvider">The service provider of the current execution.</param>
            public LocalPluginContext(IServiceProvider serviceProvider)
            {
                ServiceProvider = serviceProvider ?? throw new InvalidPluginExecutionException(nameof(serviceProvider));
                PluginExecutionContext = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));
                TracingService = (ITracingService)serviceProvider.GetService(typeof(ITracingService));
                NotificationService = (IServiceEndpointNotificationService)serviceProvider.GetService(typeof(IServiceEndpointNotificationService));
                OrganizationServiceFactory = (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));
                OrganizationService = OrganizationServiceFactory.CreateOrganizationService(PluginExecutionContext.UserId);
            }

            public IServiceProvider ServiceProvider { get; }

            public IPluginExecutionContext PluginExecutionContext { get; }

            public ITracingService TracingService { get; }

            public IServiceEndpointNotificationService NotificationService { get; }

            public IOrganizationServiceFactory OrganizationServiceFactory { get; }

            /// <summary>
            /// Organization service running as the user the step is registered to run as.
            /// </summary>
            public IOrganizationService OrganizationService { get; }

            /// <summary>
            /// Writes a message to the plugin trace log, suffixed with the correlation id and initiating user.
            /// </summary>
            /// <param name="message">The message to trace.</param>
            public void Trace(string message)
            {
                if (string.IsNullOrWhiteSpace(message) || TracingService == null)
                {
                    return;
                }

                if (PluginExecutionContext == null)
                {
                    TracingService.Trace(message);
                    return;
                }

                TracingService.Trace(
                    "{0}, Correlation Id: {1}, Initiating User: {2}",
                    message,
                    PluginExecutionContext.CorrelationId,
                    PluginExecutionContext.InitiatingUserId);
            }
        }

        /// <summary>
        /// Full name of the derived plugin class, used in trace messages.
        /// </summary>
        protected string ChildClassName => GetType().FullName;

        void IPlugin.Execute(IServiceProvider serviceProvider)
        {
            ExecuteInternal(serviceProvider);
        }

        /// <summary>
        /// Builds the <see cref="LocalPluginContext"/>, traces entry and exit, and invokes <see cref="Execute(LocalPluginContext)"/>.
        /// Dynamics 365 caches plugin instances, so derived classes must be stateless.
        /// </summary>
        /// <param name="serviceProvider">The service provider of the current execution.</param>
        private void ExecuteInternal(IServiceProvider serviceProvider)
        {
            var localContext = new LocalPluginContext(serviceProvider);
            localContext.Trace(string.Format(CultureInfo.InvariantCulture, "Entered {0}.Execute()", ChildClassName));

            try
            {
                Execute(localContext);
            }
            catch (FaultException<OrganizationServiceFault> e)
            {
                localContext.Trace(string.Format(CultureInfo.InvariantCulture, "Exception: {0}", e));
                throw new InvalidPluginExecutionException("OrganizationServiceFault", e);
            }
            finally
            {
                localContext.Trace(string.Format(CultureInfo.InvariantCulture, "Exiting {0}.Execute()", ChildClassName));
            }
        }

        /// <summary>
        /// Business logic of the plugin.
        /// </summary>
        /// <param name="localContext">Services of the current execution.</param>
        protected abstract void Execute(LocalPluginContext localContext);
    }
}
