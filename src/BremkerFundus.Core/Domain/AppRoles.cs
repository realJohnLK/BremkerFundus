using System;
using System.Collections.Generic;
using System.Text;

namespace BremkerFundus.Core.Domain
{
    public static class AppRoles
    {
        public const string ReadInventory = "ReadInventory";
        public const string EditUniforms = "EditUniforms";
        public const string EditInstruments = "EditInstruments";
        public const string ManagePeople = "ManagePeople";
        public const string ExportLists = "ExportLists";
        public const string ManageUsers = "ManageUsers";

        public static IReadOnlyList<string> All { get; } =
            [ReadInventory, EditUniforms, EditInstruments, ManagePeople, ExportLists, ManageUsers];

        public static string GetLabel(string role) => role switch
        {
            ReadInventory => "Inventar lesen",
            EditUniforms => "Uniformen bearbeiten",
            EditInstruments => "Instrumente bearbeiten",
            ManagePeople => "Personen verwalten",
            ExportLists => "Listen exportieren",
            ManageUsers => "Benutzer administrieren",
            _ => role
        };
    }
}
