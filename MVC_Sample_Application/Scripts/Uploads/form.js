

//$(".btn-submit").on('click', function (event) {
//    // alert("eventDetailsBtn");
//    var form = $(this).parents("form")[0];

//    if (form && !form.checkValidity()) {
//        event.preventDefault();
//        event.stopPropagation();
//    }

//    form.classList.add('was-validated');
//    //var FormUserJsonData = GetUsersData();
//    GetUsersData();

//})
////////////////////////////////////////////////////////////////////////////
function validate_empty_fields(event) {
    var form = $(this).parents("form")[0];

    if (form && !form.checkValidity()) {
        event.preventDefault();
        event.stopPropagation();
    }
    form.classList.add('was-validated');
}

$("#generalDetailsNextBtn").on('click', function (event) {
    validate_empty_fields.call(this, event);
    var form = $(this).parents("form")[0];
    if (form.checkValidity()) {
        $("#general-details").hide();
        $("#event-details").show();
    }
});

$('#eventDetailsNextBtn').on('click', function (event) {
    validate_empty_fields.call(this, event);
    var form = $(this).parents("form")[0];
    if (form.checkValidity()) {
        $("#event-details").hide();
        $("#pricing-and-submit").show();
    }
});

$('#submitBtn').on('click', function () {
    validate_empty_fields.call();
    var form = $(this).parents("form")[0];
    if (form.checkValidity()) {
        GetUsersData();
    }
});

$('#dateOfBirth').on("blur", function () {
    //ensure where date is valid or not 
    let dob = $(this).val();
    const pattern = /^([0-9]{4})-([0-9]{2})-([0-9]{2})$/;
});

$("input, select").on('blur', function () {
    if (this.checkValidity()) {
        $(this).removeClass('is-invalid');
        //console.log("pass");
    }
    else {
        $(this).addClass('is-invalid');
        //console.log("fail");
    }
});

$("#firstName").on("blur", function () {
    let errorMessage = '';
    if ($(this).val() == '')
        errorMessage = "Enter your first name...";

    else if ($(this).val().length < 2)
        errorMessage = "too short!!!!";

    else if ($(this).val().length > 15)
        errorMessage = "too long!!!";

    else
        errorMessage = '';

    if (errorMessage)
        $(this).siblings(".invalid-feedback").html(errorMessage).show();
    else
        $(this).siblings(".invalid-feedback").html(errorMessage).hide();

});
//$(".btn-submit").on('click', function () {
  
//    GetUsersData();

//})
function GetUsersData() {
    var formRequestParams = {
        "FirstName": $("#firstName").val(),
        "LastName": $("#lastName").val(),
        "Gender": $("#gender").val(),
        "DateOfBirth": $("#dateOfBirth").val(),
        "MotherOrFathersFirstName": $("#motherFatherFirstName").val(),
        "MotherOrFathersLastName": $("#motherFatherLastName").val(),
        "EmailAddress": $("#emailAddress").val(),
        "PinCode": $("#pinCode").val(),
        "Country": $("#country").val(),
        "TimeZone": $("#timeZone").val(),
        "PhoneNumberWithCountryCode": $("#phoneNumber").val(),
        "SeriesName": $("#seriesName").val(),
        "ChooseAFestival": $("input[name=festival]:checked").val(),
        "EventDate": $("#eventDate").val(),
        "EventTime": $("#eventTime").val(),
        "IsOtherWorkshops": $("#otherWorkshops").is(':checked'),
        "IsScheduledWorkshops": $("#scheduledWorkshops").is(':checked'),
        "IsSubscribed": $("input[name=subscribe]:checked").val()

    };
    $.ajax({
        type: 'POST',
        url: "/Form/FormSubmit",
        data: JSON.stringify(formRequestParams),
        dataType: 'json',
        contentType: 'application/json',
        success: function (result) {
            if (!result) {
                let error = result.validationKey;
            }
            
        },
        error: function (xhr) {
            //debugger
            console.log(xhr);
            console.log(xhr.responseText);
            alert("Error has occurred..");
        }
    });
}





//$(".btn-submit").on('click', function () {

//    let validFlag = true;
//    $(this).parents("form").find(".form-input[required], input[type=radio][required]").each(function () {

//        let ContentValue = $(this).val();

//        if (!ContentValue) {
//            $(this).addClass("invalid");
//            validFlag = false;
//        }
//        else {
//            $(this).removeClass("invalid");
//        }

//        let RadioName = $(this).attr("name");
//        let IsRadioBtnChecked = $(`input[name= "` + RadioName + `"]:Checked`).length > 0;
//        if (!IsRadioBtnChecked) {
//            $(this).parents(".form-check").addClass("invalid");
//            // $(this).addClass("invalid");
//            validFlag = false;
//        }
//        else {
//            $(this).parents(".form-check").removeClass("invalid");
//        }
//        console.log(ContentValue + "  " + IsRadioBtnChecked);
//    });


    //GetUsersData();

//    if (validFlag == true) {
//        $("#general-details").css("display", "none");
//        $("#event-details").css("display", "block");
//        alert("submit");
//    }
//    else
//        alert("not submitted");

//});


