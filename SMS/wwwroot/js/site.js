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



function Delete(Id) {
    swal({
        title: "Click OK if you want to delete the item",
        text: "if click ok it will be deleted for parmanently",
        icon: "warning",
        buttons: true,
        dangerMode: true
    }).then((willDelete) => {
        if (willDelete) {
            $.ajax({
                type: "Delete",
                url: '/Home/Delete',
                data: { Id: Id },
                dataType:'jsone',
                success: function (data) {
                    if (data.success) {
                        toastr.info(data.message);
                        setTimeout(reloadPage, 3000);
                    } else toastr.error(data.message);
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


