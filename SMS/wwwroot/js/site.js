



$("#Countrylst").on('change', function () {

    $.ajax({
        url: '/Home/GetState/',
        type: 'POST',
        data: { Id: $("#Countrylst").val() }, // FIXED selector
        dataType: 'json',

        success: function (result) {

            let $stateDropdown = $("#StateId");

            // Clear existing options
            $stateDropdown.empty();

            // Add default option
            $stateDropdown.append(
                $('<option></option>').val('').html('-- Select State --')
            );

            // Fill dropdown with states
            $.each(result, function (i, state) {
                $stateDropdown.append(
                    $('<option></option>').val(state.id).html(state.state)
                );
            });
        },

        error: function (xhr, status, error) {
            toastr.error("An error occurred: " + error);
        }
    });
});





function Delete(Id, tblname, lastupdatedon, lastupdatedby) {
    swal({
        title: "Are you sure?",
        text: "If so, this may take a moment. Please wait...",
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
                    data: { Id: Id, tbl: tblname, lastupdatedon: lastupdatedon, lastupdatedby: lastupdatedby },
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

$("#clonse").on('click', function () {
    modal.hide();
});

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


