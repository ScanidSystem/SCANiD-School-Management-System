$(document).ready(function () {

    $(".only-text").on("input", function () {
        this.value = this.value.replace(/[^a-zA-Z]/g, '');
    });

    $(".only-number").on("input", function () {
        this.value = this.value.replace(/\D/g, '').slice(0, 10);
    });

    $(".only-email").on("input", function () {
        this.value = this.value.replace(/[^a-zA-Z0-9@._-]/g, '');
    });

    $(".only-aadhar").on("input", function () {
        this.value = this.value.replace(/\D/g, '').slice(0, 12);
    });

    $(".only-pan").on("input", function () {
        let value = this.value.toUpperCase();
        value = value.replace(/[^A-Z0-9]/g, '');
        this.value = value.slice(0, 10);
    });

    $(".only-alpha-numeric").on("input", function () {
        this.value = this.value.replace(/[^a-zA-Z0-9]/g, '');
    });

    $(".only-gst").on("input", function () {
        let value = this.value.toUpperCase();
        value = value.replace(/[^A-Z0-9]/g, '');
        this.value = value.slice(0, 15);
    });

    $(".only-pincode").on("input", function () {
        this.value = this.value.replace(/\D/g, '').slice(0, 6);
    });

    $(".only-url").on("input", function () {
        this.value = this.value.replace(/[^a-zA-Z0-9:/?.&=_\-]/g, '');
    });

    // File validation (example: only PDF, max 2MB)
    $(".file-upload").on("change", function () {
        var file = this.files[0];

        if (file) {
            var allowedTypes = ["application/pdf"];
            var maxSize = 2 * 1024 * 1024;

            if (!allowedTypes.includes(file.type)) {
                alert("Only PDF files allowed");
                this.value = "";
            }

            if (file.size > maxSize) {
                alert("File size must be less than 2MB");
                this.value = "";
            }
        }
    });

    // Reset form + validation
    //$(".btn-reset").click(function () {
    //    var form = $(this).closest("form");
    //    form[0].reset();
    //    form.validate().resetForm();
    //    form.find(".input-validation-error").removeClass("input-validation-error");
    //});

});