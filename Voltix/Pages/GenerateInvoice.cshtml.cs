using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Voltix.DTO;
using Voltix.Model;
using Voltix.Services;

namespace Voltix.Pages
{
    public class GenerateInvoiceModel : OwnerPageModel
    {
        private readonly IInvoiceService _invoiceService;

        public GenerateInvoiceModel(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        [BindProperty]
        public string MeterNumber { get; set; } = string.Empty;

        public Invoice? GeneratedInvoice { get; set; }

        public List<InvoiceSummaryDto> TodayGeneratedInvoices { get; set; } = new();

        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }

        public void OnGet()
        {
        }

       
        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(MeterNumber))
            {
                ErrorMessage = "Please enter the meter number.";
                return Page();
            }

            try
            {
                GeneratedInvoice = await _invoiceService.GenerateInvoiceAsync(MeterNumber, CurrentOwnerId);

                if (GeneratedInvoice == null)
                {
                    ErrorMessage = $"No readings or subscriber found associated with meter number: {MeterNumber}";
                }
                else
                {
                    SuccessMessage = $"Invoice created successfully for meter number {MeterNumber}!";
                }
            }
            catch (InvalidOperationException ex)
            {
                ErrorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"An error occurred while generating the invoice: {ex.Message}";
            }

            return Page();
        }

        
        public async Task<IActionResult> OnPostGenerateDueTodayAsync()
        {
            try
            {
                TodayGeneratedInvoices = await _invoiceService.GenerateDailyDueInvoicesWithDetailsAsync(CurrentOwnerId);
                int count = TodayGeneratedInvoices.Count;

                
                if (count == 0)
                {
                    SuccessMessage = "No invoices were due for generation today.";
                }
        
                else
                {
                    SuccessMessage = $"Generated {count} invoices due for today!";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error generating daily invoices: {ex.Message}";
            }

            return Page();
        }
        public async Task<IActionResult> OnPostPublishTodayAsync()
        {
            try
            {
                int count = await _invoiceService.PublishTodayInvoiceAsync(CurrentOwnerId);

                if (count == 0)
                {
                    ErrorMessage = "No unpublished invoices found for today to publish.";
                }
                else
                {
                    SuccessMessage = $"Successfully published {count} invoices for today! They are now visible to subscribers.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error publishing invoices: {ex.Message}";
            }

            return Page();
        }
    }
}