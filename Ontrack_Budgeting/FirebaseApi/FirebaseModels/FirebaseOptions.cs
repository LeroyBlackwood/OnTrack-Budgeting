using OnTrack_Budgeting.Models;
using OnTrack_Budgeting.Models.AddressModel;
using OnTrack_Budgeting.Models.BudgetModel.ExpensesModel;
using OnTrack_Budgeting.Models.BudgetModel.IncomeModel;
using SQLite;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace OnTrack_Budgeting.FirebaseApi.FirebaseModels
{
    // This class represents the configuration options
    // needed to connect to Firebase services.
    public sealed class FirebaseOptions
    {
        public string ApiKey { get; set; } = string.Empty;
        public string ProjectId { get; set; } = string.Empty;
        public string FirestoreDatabase { get; set; } = "(default)";
    }
}
    