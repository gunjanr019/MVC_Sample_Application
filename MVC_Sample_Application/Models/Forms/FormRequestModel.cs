using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_Sample_Application.Models.Forms
{
    public class FormRequestModel
    {
        //Attribute ANNOTATION
        //FIRSTNAME
        [Required(ErrorMessage = "Please enter valid First Name")]
        [StringLength(50, ErrorMessage = "the string must be {2} char long..", MinimumLength = 2)]
        [RegularExpression("[A-Za-z ]*", ErrorMessage = "Please enter valid first name")]
        public string FirstName {  get; set; }



        //LASTNAME
        [StringLength(50, ErrorMessage = "the string must be {2} char long..", MinimumLength = 2)]
        [RegularExpression("[A-Za-z ]*", ErrorMessage = "Please enter valid last name")]
        public string LastName { get; set; }



        //GENDER
        [Required(ErrorMessage = "Please choose gender")]
        public string Gender {  get; set; }


        //DATE OF BIRTH
        [Required(ErrorMessage = "Please choose DOB")]
        public DateTime DateOfBirth {  get; set; }

        //MOTHER OR FATHER'S FIRST NAME
        [Required(ErrorMessage = "Please enter valid First Name")]
        [RegularExpression("[A-Za-z ]*", ErrorMessage = "Please enter valid parents first name")]
        public string MotherOrFathersFirstName {  get; set; }


        //MOTHER OR FATHER'S LAST NAME
        [RegularExpression("[A-Za-z ]*", ErrorMessage = "Please enter valid parents last name")]
        public string MotherOrFathersLastName {  get; set; }


        //EMAIL ADDRESS
        [Required(ErrorMessage = "Please enter valid Email Address")]
        [EmailAddress(ErrorMessage ="Invalid Email format")]
        public string EmailAddress {  get; set; }


        //PINCODE
        [Required(ErrorMessage = "Please enter valid Pin Code")]
        public int PinCode {  get; set; }


        //COUNTRY
        [Required(ErrorMessage = "Please Choose Country")]
        public string Country {  get; set; }


        //TIMEZONE
        [Required(ErrorMessage = "Please Choose TimeZone")]
        public string TimeZone {  get; set; }


        //PHONE NUMBER
        [Required(ErrorMessage = "Please enter valid Phone Number")]
        [StringLength(13,ErrorMessage = "Invalid Phone Number", MinimumLength = 10)]
        public string PhoneNumberWithCountryCode { get; set; }


        //SERIES NAME
        [Required(ErrorMessage = "Please enter valid Series Name")]
        public string SeriesName {  get; set; }


        //FESTIVAL
        [Required(ErrorMessage = "Please Choose festival")]
        //[Display(Name = "festival")]
        public string ChooseAFestival {  get; set; }


        //EVENT DATE
        [Required(ErrorMessage = "Please choose Event date")]
        public string EventDate {  get; set; }


        //EVENT TIME
        [Required(ErrorMessage = "Please choose Event time")]
        public string EventTime { get; set; }


        //OTHER WORKSHOPS
        [Required(ErrorMessage = "Please select checkbox")]
        public bool IsOtherWorkshops {  get; set; }


        //SCHEDULED WORKSHOPS
        [Required(ErrorMessage = "Please select checkbox")]
        public bool IsScheduledWorkshops { get; set; }


        //SUBSCRIBE
        [Required(ErrorMessage = "Please tick")]
        public bool IsSubscribed {  get; set; }
    }
}