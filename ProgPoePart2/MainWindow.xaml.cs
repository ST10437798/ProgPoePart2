using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32; // Required for OpenFileDialog

namespace WpfClaimSystem
{
    // Simple data structure to represent a claim
    public class Claim
    {
        public int ClaimId { get; set; }
        public double HoursWorked { get; set; }
        public double HourlyRate { get; set; }

        // FIX: Made these properties nullable (string?) to resolve CS06718
        public string? Notes { get; set; }
        public string? DocumentName { get; set; }
        public string? Status { get; set; }

        public double TotalAmount => HoursWorked * HourlyRate;
    }

    public partial class MainWindow : Window
    {
        // Collection to hold the pending claims (in-memory, supports real-time updates for GUI)
        public ObservableCollection<Claim> Claims { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            Claims = new ObservableCollection<Claim>();

            // Link the DataGrid in the Coordinator/Manager tab to the Claims collection
            VerificationDataGrid.ItemsSource = Claims;

            // Mock claim for initial demonstration
            Claims.Add(new Claim
            {
                ClaimId = 1001,
                HoursWorked = 10.5,
                HourlyRate = 250.00,
                Notes = "Contract work for the new module development.",
                DocumentName = "Timesheet_Oct.pdf",
                Status = "Pending"
            });
        }

        /// <summary>
        /// 1. Lecturer can submit their claims. Includes basic validation.
        /// </summary>
        private void SubmitClaim_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Basic Input Validation
                if (!double.TryParse(TxtHoursWorked.Text, out double hoursWorked) || hoursWorked <= 0)
                {
                    MessageBox.Show("Please enter a valid number greater than zero for Hours Worked.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!double.TryParse(TxtHourlyRate.Text, out double hourlyRate) || hourlyRate <= 0)
                {
                    MessageBox.Show("Please enter a valid number greater than zero for Hourly Rate.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (LblUploadedFileName.Text == "No file uploaded")
                {
                    MessageBox.Show("Please upload a supporting document before submitting.", "Upload Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Create a new claim
                var newClaim = new Claim
                {
                    ClaimId = Claims.Count + 1001, // Simple ID generation
                    HoursWorked = hoursWorked,
                    HourlyRate = hourlyRate,
                    Notes = TxtNotes.Text,
                    DocumentName = LblUploadedFileName.Text,
                    Status = "Pending" // Initial status (Feature 4)
                };

                Claims.Add(newClaim);

                // Update the lecturer's status tracking (Feature 4)
                LblClaimStatus.Text = $"Claim #{newClaim.ClaimId} submitted successfully. Status: Pending";

                // Clear the form for a clean experience
                TxtHoursWorked.Clear();
                TxtHourlyRate.Clear();
                TxtNotes.Clear();
                LblUploadedFileName.Text = "No file uploaded";

                MessageBox.Show("Claim submitted successfully!", "Submission Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                // Graceful error handling (Feature 5)
                MessageBox.Show($"An unexpected system error occurred: {ex.Message}", "System Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 3. Lecturer can upload supporting documents. Includes file type/size limits simulation.
        /// </summary>
        private void UploadDocuments_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            // Restrict file types (Feature 3 requirement)
            openFileDialog.Filter = "Claim Documents (*.pdf;*.docx;*.doc;*.xlsx)|*.pdf;*.docx;*.doc;*.xlsx";
            openFileDialog.Title = "Select Supporting Document";

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    FileInfo fileInfo = new FileInfo(openFileDialog.FileName);
                    long fileSizeLimit = 5 * 1024 * 1024; // 5 MB limit (Feature 3 consideration)

                    if (fileInfo.Length > fileSizeLimit)
                    {
                        MessageBox.Show("File size exceeds the 5MB limit. Please upload a smaller file.", "File Too Large", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    // Display the file name on the form (Feature 3 requirement)
                    LblUploadedFileName.Text = openFileDialog.SafeFileName;
                    MessageBox.Show($"Document '{openFileDialog.SafeFileName}' uploaded successfully!", "Upload Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    // Handle potential file system or access errors (Feature 5)
                    MessageBox.Show($"Error uploading file: {ex.Message}", "Upload Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// 2. Coordinator/Manager Approve button logic. Updates status in real-time (Feature 4).
        /// </summary>
        private void Approve_Click(object sender, RoutedEventArgs e)
        {
            // Get the Claim object from the button's DataContext
            if (sender is Button button && button.DataContext is Claim claim)
            {
                // Update claim status in real-time (Feature 4)
                claim.Status = "Approved";

                // Refresh the DataGrid to show the status change
                VerificationDataGrid.Items.Refresh();

                // Update Lecturer's status view for immediate feedback
                if (LblClaimStatus.Text != null && LblClaimStatus.Text.Contains($"Claim #{claim.ClaimId}"))
                {
                    LblClaimStatus.Text = $"Claim #{claim.ClaimId} has been **Approved**!";
                }

                MessageBox.Show($"Claim #{claim.ClaimId} has been Approved!", "Approval Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// 2. Coordinator/Manager Reject button logic. Updates status in real-time (Feature 4).
        /// </summary>
        private void Reject_Click(object sender, RoutedEventArgs e)
        {
            // Get the Claim object from the button's DataContext
            if (sender is Button button && button.DataContext is Claim claim)
            {
                // Update claim status in real-time (Feature 4)
                claim.Status = "Rejected";

                // Refresh the DataGrid to show the status change
                VerificationDataGrid.Items.Refresh();

                // Update Lecturer's status view for immediate feedback
                if (LblClaimStatus.Text != null && LblClaimStatus.Text.Contains($"Claim #{claim.ClaimId}"))
                {
                    LblClaimStatus.Text = $"Claim #{claim.ClaimId} has been **Rejected**.";
                }

                MessageBox.Show($"Claim #{claim.ClaimId} has been Rejected.", "Rejection Noted", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}