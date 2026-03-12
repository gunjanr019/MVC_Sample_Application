using Antlr.Runtime.Misc;
using MVC_Sample_Application.Models;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVC_Sample_Application.Repository
{
    public class FormDetails
    {

        public FormViewModel GetFormDetails()
        {
            FormViewModel form = new FormViewModel {
                BrandImage = "../Images/circle.png",
                BrandName = "Simple Plan",
                AlreadyMember = "Already a member ?",
                Login = "Login",
                FormHeading = "Let's get you started",
                FormSubHeading = "Enter the details to get going",
                FormStepGeneralDetails = "General Details",
                FormStepEventDetails = "Event Details",
                FormStepPricingAndSubmit = "Pricing And Submit",

                FormStepFirstIcon = "../Images/circle-1.png",
                FormStepSecondIcon = "../Images/circle-2.png",
                FormStepThirdIcon = "../Images/circle-3.png",

                NextButton = "Next",


                //FORM - STEP -1
                FirstNameLabel = "First Name",
                FirstNamePlaceholder = "Enter your First Name",
                FirstNameRequiredValidation = "Please enter first name",

                LastNameLabel = "Last Name",
                LastNamePlaceholder = "Enter your Last Name",

                GenderLabel = "Gender",
                GenderPlaceholder = "Select",

                GenderDropdownOption = new Dictionary<string, string> { { "Female", "Female" }, { "Male", "Male" } },
                GenderRequiredValidation = "Please choose gender.",

                DateOfBirthLabel = "Date Of Birth",
                DateOfBirthPlaceholder = "enter your Date Of Birth",
                DateOfBirthRequiredValidation = "Please enter Date Of Birth",

                MotherOrFatherFirstNameLabel = "Mother/Father's First Name",
                MotherOrFatherFirstNamePlaceholder = "Enter First Name",
                MotherOrFatherFirstNameRequiredValidation = "Please enter mother's or father's first name",

                MotherOrFatherLastNameLabel = "Last Name",
                MotherOrFatherLastNamePlaceHolder = "Enter Last Name",

                EmailAddressLabel = "Email Address",
                EmailAddressPlaceholder = "Enter your Email Address",
                EmailAddressRequiredValidation = "Please enter email address",

                PinCodeLabel = "Pin Code",
                PinCodePlaceholder = "Enter your area's Pin Code",
                PinCodeRequiredValidation = "Please enter Pincode",

                CountryLabel = "Country",
                CountryPlaceholder = "Select",
                CountryDropdownOption = new Dictionary<string, string> { 
                    { "India", "India" }, 
                    { "Nepal", "Nepal"}, 
                    { "Sri Lanka", "Sri Lanka" } },
                CountryRequiredValidation = "Please choose country",

                TimeZoneLabel = "Time Zone",
                TimeZonePlaceholder = "Select",
                TimeZoneDropDownOption = new Dictionary<string, string> { 
                    { "IST", "IST - Indian Standard Time - GMT +5:30" }, 
                    { "UTC", "UTC - Coordinated Universal Time - GMT +0:00"},
                    { "EST", "EST - Eastern Standard Time - GMT -5:00"},
                    { "PST", "PST - Pacific Standard Time - GMT -8:00"} },
                
                TimeZoneRequiredValidation = "please select timezone",

                PhoneNumberWithCountryCodeLabel = "Phone Number (include country code)",
                PhoneNumberWithCountryCodePlaceholder = "Enter your Phone Number",
                PhoneNumberWithCountryCodeRequiredValidation = "Please enter your phone number",

                //FORM - STEP - 2
                SeriesNameLabel = "Series Name",
                SeriesNameDropdownOption = new Dictionary<string, string> { 
                    { "Indian Festivals", "Indian Festivals"},
                    { "Nepali Festivals", "Nepali Festivals"},
                    { "Sri Lankan Festivals", "Sri Lankan Festivals"} },

                RadioLabel_Festival = "",
                RadioLabel_FestivalOption = new Dictionary<string, string> {
                    { "Holi", "Holi"},
                    { "Diwali", "Diwali"},
                    { "Dussehra", "Dussehra"}
                },

                //EVENTDATE  USE KEY VALUE PAIR
                EventDateLabel = "Date",
                EventDatePlaceholder = "Select",
                EventDateDropdownOption = new Dictionary<string, string> {
                    { "IST", "IST - Indian Standard Time - GMT + 5:30"},
                    { "UTC", "UTC - Coordinated Universal Time -GMT + 0:00"},
                    { "EST", "EST - Eastern Standard Time -GMT - 5:00"},
                    { "PST", "PST - Pacific Standard Time -GMT - 8:00"}
                },


            //EVENTTIME - USE KEY VALUE PAIR
                EventTimeLabel = "Time",
                EventTimePlaceholder = "Select",
                EventTimeDropdownOption = new Dictionary<string, string> {
                    { "01:30PM IST", "01:30PM IST"},
                    { "02:30PM IST", "02:30PM IST"},
                    { "03:30PM IST", "03:30PM IST"} },

                //CHECKBOXES
                CheckboxLabel_OtherWorkshops = "Show other workshops in this series",
                CheckboxLabel_scheduledWorkshops = "Show scheduled workshops from other series",

                SubTotalBillHeading = "Sub Total",
                SubTotalBillText = "Your subtotal is as below",
                BillPriceLabel = "Price",
                BillPriceMoney = "1000",
                BillPriceTotalLabel = "Total",
                BillPriceTotalMoney = "1000",

                RadioLabel_Subscribe = "I wish to subscribe to Simple Plan's posts",
                Radio_Subscribe_Description = "By clicking on 'Yes' you give Simple Plan the permission " +
                "to send your information and updates about Simple Plan via Whatsapp and email"


            };
            return form;
        }
    }
}