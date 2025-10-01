using Hangfire.Console;
using Hangfire.Server;
using System;
using System.Collections.Generic;
using System.Threading;

namespace HangfirePOC.Services
{
    public class AlertService
    {
        private static readonly List<string> SentAlerts = new List<string>();

        public void SendAlerts(List<string> recipients, string message, PerformContext context)
        {
            int total = recipients.Count;
            int processed = 0;

            var progress = context.WriteProgressBar();

            foreach (var recipient in recipients)
            {
                if (SentAlerts.Contains(recipient))
                {
                    context.WriteLine($"Duplicate skipped: {recipient}");
                    continue;
                }

                SentAlerts.Add(recipient);

                // Simulate sending
                Thread.Sleep(1000);
                processed++;

                progress.SetValue((processed * 100) / total);
                context.WriteLine($"Sent to {recipient} ({processed}/{total})");
            }

            context.WriteLine("✅ All alerts processed!");
        }
    }
}
