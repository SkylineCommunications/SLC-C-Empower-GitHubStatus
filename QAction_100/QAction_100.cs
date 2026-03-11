using Skyline.DataMiner.Scripting;
using System;
using System.Collections.Generic;

/// <summary>
/// DataMiner QAction Class: QActionName.
/// </summary>
public static class QAction
{
    /// <summary>
    /// The QAction entry point.
    /// </summary>
    /// <param name="protocol">Link with SLProtocol process.</param>
    public static void Run(SLProtocolExt protocol)
    {
        try
        {
            var content = (string)protocol.GetParameter(Parameter.getcomponents_responsecontent);
            var root = System.Text.Json.JsonSerializer.Deserialize<Rootobject>(content);
            var rows = new List<QActionTableRow>();
            foreach (Component component in root.components)
            {
                var row = new ServicesQActionRow
                {
                    Servicesinstance = component.id,
                    Componentsname = component.name,
                    Componentsstatus = component.status,
                };

                rows.Add(row);
            }

            protocol.services.FillArray(rows);
        }
        catch (Exception ex)
        {
            protocol.Log($"QA{protocol.QActionID}|{protocol.GetTriggerParameter()}|Run|Exception thrown:{Environment.NewLine}{ex}", LogType.Error, LogLevel.NoLogging);
        }
    }
}

public class Rootobject
{
    public Page page { get; set; }
    public Component[] components { get; set; }
}

public class Page
{
    public string id { get; set; }
    public string name { get; set; }
    public string url { get; set; }
    public string time_zone { get; set; }
    public DateTime updated_at { get; set; }
}

public class Component
{
    public string id { get; set; }
    public string name { get; set; }
    public string status { get; set; }
    public DateTime created_at { get; set; }
    public DateTime updated_at { get; set; }
    public int position { get; set; }
    public string description { get; set; }
    public bool showcase { get; set; }
    public string start_date { get; set; }
    public object group_id { get; set; }
    public string page_id { get; set; }
    public bool group { get; set; }
    public bool only_show_if_degraded { get; set; }
}
