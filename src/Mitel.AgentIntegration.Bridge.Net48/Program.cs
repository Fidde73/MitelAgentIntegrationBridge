using System;
using System.IO;
using System.IO.Pipes;
using System.Reflection;
using System.Text;
using System.Threading;

namespace Mitel.AgentIntegration.Bridge.Net48
{
    internal static class Program
    {
        private const string DefaultAgentBinPath = @"C:\Program Files (x86)\Mitel\MiCC Enterprise\Applications\Bin";

        private static int Main(string[] args)
        {
            var pipeName = GetArg(args, "--pipe") ?? "mitel-agent-integration-" + Guid.NewGuid().ToString("N");
            var agentBinPath = GetArg(args, "--agent-bin") ?? DefaultAgentBinPath;

            try
            {
                Directory.SetCurrentDirectory(agentBinPath);
                AppDomain.CurrentDomain.AssemblyResolve += (_, e) => ResolveFromAgentBin(agentBinPath, e.Name);

                var assemblyPath = Path.Combine(agentBinPath, "AgentIntegration.dll");
                if (!File.Exists(assemblyPath))
                {
                    throw new FileNotFoundException("AgentIntegration.dll was not found.", assemblyPath);
                }

                var server = new BridgeServer(pipeName, assemblyPath);
                server.Run();
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex);
                return 1;
            }
        }

        private static string GetArg(string[] args, string name)
        {
            for (var i = 0; i < args.Length - 1; i++)
            {
                if (string.Equals(args[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    return args[i + 1];
                }
            }

            return null;
        }

        private static Assembly ResolveFromAgentBin(string agentBinPath, string assemblyName)
        {
            var simpleName = new AssemblyName(assemblyName).Name + ".dll";
            var path = Path.Combine(agentBinPath, simpleName);
            return File.Exists(path) ? Assembly.LoadFrom(path) : null;
        }
    }
}
