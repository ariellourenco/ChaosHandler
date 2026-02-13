using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ChaosHandler
{
    public static class Listener
    {
        static IDisposable networkSubscription;
        static IDisposable chaosSubscription;
        static IDisposable traceSubscription;
        static IDisposable listenerSubscription = DiagnosticListener.AllListeners.Subscribe(new DiagnosticListenerObserver());

        private class DiagnosticListenerObserver : IObserver<DiagnosticListener>
        {
            private sealed class EventObserver : IObserver<KeyValuePair<string, object?>>
            {
                private readonly Action<KeyValuePair<string, object?>> _onNext;

                public EventObserver(Action<KeyValuePair<string, object?>> onNext)
                {
                    _onNext = onNext ?? throw new ArgumentNullException(nameof(onNext));
                }

                public void OnNext(KeyValuePair<string, object?> value)
                {
                    _onNext(value);
                }

                public void OnError(Exception error)
                {
                }

                public void OnCompleted()
                {
                }
            }

            public void OnNext(DiagnosticListener listener)
            {
                //////We get a callback of every Diagnostics Listener that is active in the system(past present or future)
                //if (listener.Name == "System.Net.Http.Desktop")
                //{
                //    lock (listener)
                //    {
                //        if (networkSubscription != null)
                //            networkSubscription.Dispose();

                //        networkSubscription = listener.Subscribe((KeyValuePair<string, object> evnt) =>
                //            Console.WriteLine("From Listener {0} Received Event {1} with payload {2}",
                //            listener.Name, evnt.Key, evnt.Value.ToString()));
                //    }
                //}

                if (listener.Name == "Microsoft.Graph.ChaosHandler")
                {
                    lock (listener)
                    {
                        if (Listener.chaosSubscription != null)
                            Listener.chaosSubscription.Dispose();

                        Listener.chaosSubscription = listener.Subscribe(new EventObserver(evnt => {
                            var oldcolor = Console.ForegroundColor;
                            try
                            {
                                Console.ForegroundColor = ConsoleColor.Cyan;
                                var response = (HttpResponseMessage)evnt.Value;
                                
                                Console.WriteLine("{0}: Event {1} with response {2}",
                                listener.Name, evnt.Key, response.StatusCode);
                                Console.WriteLine($"Waiting for {response.Headers.RetryAfter.Delta} secs");

                            } catch (Exception ex)
                            {
                                Console.WriteLine($"Listener failure: {ex.Message}");
                            } finally
                            {
                                Console.ForegroundColor = oldcolor;
                            }
                        }));

                    }
                }
                if (listener.Name == "Microsoft.Graph.GraphTraceHandler")
                {
                    lock (listener)
                    {
                        if (Listener.traceSubscription != null)
                            Listener.traceSubscription.Dispose();

                        Listener.traceSubscription = listener.Subscribe(new EventObserver(evnt => {
                            var oldcolor = Console.ForegroundColor;
                            try
                            {
                                Console.ForegroundColor = ConsoleColor.Green;
                                switch (evnt.Key)
                                {
                                    case "MicrosoftGraphCall.Start":
                                        dynamic payload = evnt.Value;
                                        var request = payload.request as HttpRequestMessage;
                                        Console.WriteLine($"{listener.Name}: {request.Method} {request.RequestUri.OriginalString}");
                                        break;
                                    case "MicrosoftGraphCall.Stop":
                                        dynamic stopPayload = evnt.Value;
                                        var response = stopPayload.response as HttpResponseMessage;

                                        Console.WriteLine($"{listener.Name}: {response.StatusCode} Duration: {Activity.Current.Duration}");
                                        break;
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Listener failure: {ex.Message}");
                            }
                            finally
                            {
                                Console.ForegroundColor = oldcolor;
                            }

                        }));

                    }
                }
            }

            public void OnError(Exception error)
            {
            }

            public void OnCompleted()
            {
            }
        }

        public static void Init() { 
        }
    }
}
