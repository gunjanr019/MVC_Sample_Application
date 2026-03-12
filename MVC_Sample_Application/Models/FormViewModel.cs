using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVC_Sample_Application.Models
{
    public class FormViewModel
    {
        public string BrandImage {  get; set; }

        public string BrandName { get; set; }

        public string AlreadyMember {  get; set; }

        public string Login {  get; set; }

        public string FormHeading { get; set; }
        public  string FormSubHeading { get; set; }

        public string FormStepGeneralDetails { get; set; }
        public string FormStepEventDetails { get; set; }
        public string FormStepPricingAndSubmit { get; set; }


        //
        public string FormStepFirstIcon {  get; set; }
        public string FormStepSecondIcon {  get; set; }
        public string FormStepThirdIcon {  get; set; }

        //NEXT BUTTON
        public string NextButton {  get; set; }


        //FORM - STEP -1
        //FIRST NAME
        public string FirstNameLabel { get; set; }
        public string FirstNamePlaceholder { get; set; }
        public string FirstNameRequiredValidation {  get; set; }

        //LAST NAME
        public string LastNameLabel { get; set; }
        public string LastNamePlaceholder { get; set; }


        //GENDER 
        public string GenderLabel {  get; set; }
        public string GenderPlaceholder {  get; set; }
        public Dictionary<string, string> GenderDropdownOption { get; set; }
        //public string GenderFieldOption_Male {  get; set; }
        //public string GenderFieldOption_Female { get; set; }
        public string GenderRequiredValidation { get; set; }


        //Date Of Birth
        public string DateOfBirthLabel { get; set; } 
        public string DateOfBirthPlaceholder{ get; set; } 
        public string DateOfBirthRequiredValidation {  get; set; }


        //MOTHER or FATHER FIRST NAME
        public string MotherOrFatherFirstNameLabel { get; set; }
        public string MotherOrFatherFirstNamePlaceholder { get; set; }
        public string MotherOrFatherFirstNameRequiredValidation { get; set; }


        //MOTHER or FATHER LAST NAME
        public string MotherOrFatherLastNameLabel {  get; set; }
        public string MotherOrFatherLastNamePlaceHolder {  get; set; }


        //EMAIL ADDRESS
        public string EmailAddressLabel {  get; set; }
        public string EmailAddressPlaceholder {  get; set; }
        public string EmailAddressRequiredValidation { get; set; }


        //PIN CODE
        public string PinCodeLabel {  get; set; }
        public string PinCodePlaceholder {  get; set; }
        public string PinCodeRequiredValidation { get; set; }


        //COUNTRY
        public string CountryLabel {  get; set; }
        public string CountryPlaceholder {  get; set; }
        public Dictionary<string, string> CountryDropdownOption { get; set; }
        //public string CountryFieldOption_India {  get; set; }
        //public string CountryFieldOption_Nepal {  get; set; }
        //public string CountryFieldOption_SriLanka {  get; set; }
        public string CountryRequiredValidation { get; set; }


        //TIMEZONE
        public string TimeZoneLabel {  get; set; }
        public string TimeZonePlaceholder {  get; set; }

        public Dictionary<string, string> TimeZoneDropDownOption { get; set; }
        //public string TimeZoneFieldOption_IST {  get; set; }
        //public string TimeZoneFieldOption_UTC {  get; set; }
        //public string TimeZoneFieldOption_EST {  get; set; }
        //public string TimeZoneFieldOption_PST {  get; set; }
        public string TimeZoneRequiredValidation { get; set; }


        //PHONE NUMBER WITH COUNTRY CODE
        public string PhoneNumberWithCountryCodeLabel {  get; set; }
        public string PhoneNumberWithCountryCodePlaceholder {  get; set; }
        public string PhoneNumberWithCountryCodeRequiredValidation { get; set; }

        //FORM - STEP -2
        //SERIES NAME
        public string SeriesNameLabel { get; set; }
        public string SeriesNamePlaceholder { get; set; }
        public Dictionary<string, string> SeriesNameDropdownOption {  get; set; }


        //FESTIVAL
        public string RadioLabel_Festival {  get; set; }
        public Dictionary<string, string> RadioLabel_FestivalOption {  get; set; }


        //EVENT DATE 
        public string EventDateLabel {  get; set; }
        public string EventDatePlaceholder { get; set; }

        public Dictionary<string, string> EventDateDropdownOption { get; set; } 

        //TIME
        public string EventTimeLabel { get; set; }
        public string EventTimePlaceholder { get; set; }
        public Dictionary<string, string> EventTimeDropdownOption { get; set; } 


        //
        public string CheckboxLabel_OtherWorkshops {  get; set; }
        public string CheckboxLabel_scheduledWorkshops { get; set; }


        //FORM - STEP -3
        public string SubTotalBillHeading { get; set; }
        public string SubTotalBillText { get; set; }
        public string BillPriceLabel { get; set; }
        public string BillPriceMoney { get; set; }
        public string BillPriceTotalLabel { get; set; }
        public string BillPriceTotalMoney { get; set; }

        public string RadioLabel_Subscribe {  get; set; }
        public string Radio_Subscribe_Description {  get; set; }



    }
}