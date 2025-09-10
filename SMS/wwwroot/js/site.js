// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.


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

