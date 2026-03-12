
$("#btnUpdateUserDetail2").click(function () {
    alert("this event gets called using jquery id selector");
    UpdateUserDetail();
});

$(".updateUserDetail").click(function () {
    alert("updateUserDetail");
    UpdateUserDetail();
});

$(".practice .updateUserDetail1").click(function () {
    alert("4 --> practice updateUserDetail");
    UpdateUserDetail();
});
function UpdateUserDetail() {
    var usersJson = GetSampleUsersList();
    //var usersJson = 'Gunjan';
    alert("executed upto here");
    alert(usersJson);
    var getReportColumnsParams = {
        "usersJson": usersJson
    };
    $.ajax({
        type: "POST",
        async: false,
        url: '/Data/UpdateUsersDetails',
        data: getReportColumnsParams,
        datatype:'json',
        contentType: 'application/json',
        success: function (result) {
            alert(result);
        },
        error: function (xhr) {
            //debugger;
            console.log(xhr.responseText);
            alert("Error has occurred..");
        }
    });
}
function GetSampleUsersList() {
    var userDetails = {};
    var usersList = [];
    for (var i = 1; i <= 3; i++) {
        userDetails["UserId"] = i;
        userDetails["UserName"] = "User- " + i;
        userDetails["Company"] = "Company- " + i;
        usersList.push(userDetails);
    }
    return JSON.stringify(usersList);
}