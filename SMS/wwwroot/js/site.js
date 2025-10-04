// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.


//$("#birthCountryId").on('change', function () {
//    debugger; // Correct usage of debugger
//    $.ajax({
//        //url: '@Url.Action("GetState", "Home")', // Make sure controller is correct
//        url: '/Home/GetState/',
//        type: 'POST',
//        data: { Id: $(this).val() },
//        dataType: 'json',
//        success: function (result) {
//            // Get the dropdown
//            let $stateDropdown = $("#birthStateId");

//            // Clear existing options
//            $stateDropdown.empty();

//            // Optional: Add default "Select" option
//            $stateDropdown.append($('<option></option>').val('').html('-- Select State --'));

//            // Populate new options
//            $.each(result, function (i, state) {
//                $stateDropdown.append(
//                    $('<option></option>').val(state.id).html(state.state)
//                );
//            });
//        },
//        error: function (xhr, status, error) {
//            console.error("AJAX Error:", error);
//        }
//    });
//});

$("#clonse").on('click', function () {
    modal.hide();
});


    $("#Countrylst").on('change', function () {
        debugger; // Correct usage of debugger
        $.ajax({
            //url: '@Url.Action("GetState", "Home")', // Make sure controller is correct
            url:'/Home/GetState/',
            type: 'POST',
            data: { Id: $(this).val() },
            dataType: 'json',
            success: function (result) {
                // Get the dropdown
                let $stateDropdown = $("#StateId");

                // Clear existing options
                $stateDropdown.empty();
               
                // Optional: Add default "Select" option
                $stateDropdown.append($('<option></option>').val('').html('-- Select State --'));

                // Populate new options
                $.each(result, function (i, state) {
                    $stateDropdown.append(
                        $('<option></option>').val(state.id).html(state.state)
                    );
                });
            },
            error: function (xhr, status, error) {
                console.error("AJAX Error:", error);
            }
        });
    });



function Delete(Id, tblname) {
    swal({
        title: "Are you sure?",
        text: "Please wait while we delete the item.",
        icon: "warning",
        buttons: {
            cancel: "Cancel",
            confirm: {
                text: "OK",
                value: true,
                visible: true,
                className: "",
                closeModal: true
            }
        },
        dangerMode: true,
        closeOnClickOutside: false,
        closeOnEsc: false,
    }).then((willDelete) => {
        if (willDelete) {
            $.ajax(
                {
                    url: '/Home/Delete',
                    type: 'post',
                    data: { Id: Id, tbl: tblname },
                    success: function (data) {
                        debugger;
                        if (data.success) {
                            setTimeout(reloadPage, 3000);
                            toastr.options = {
                                closeButton: true,
                                progressBar: true,
                                timeOut: 3000,
                                extendedTimeOut: 1000
                            };
                            toastr.info(data.message);

                        } else {
                            toastr.error(data.message);
                        }
                    },
                    error: function (xhr, status, error) {
                        toastr.error("An error occurred: " + error);
                    }
                });
        }
    });
}


function reloadPage() {
    window.location.reload();
}



//$("#StateId").on('change', function () {
//    $.ajax({
//        url: '/Home/GetCityName/',
//        data: { Id: $('#StateId').val() },
//        type: 'Post',
//        //contentType: 'application/json',
//        dataType: 'json',
//        success: function (result) {
//            let $cityname = $("#CityId");
//            $cityname.empty();
//            $cityname.append($('<option></option>').val('').html('-- Select City --'));
//            $.each(result, function (i, city) {
//                debugger;
//                $cityname.append($('<option></option>').val(city.id).html(city.cityName));
//            });

//        },
//        error: function () {
//            alert("Something wrong");
//        }
//    });
//});


