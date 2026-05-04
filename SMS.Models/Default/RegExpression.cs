
    public class RegExpression
    {

    // Regular Expressions for common validation patterns

    public const string OnlyAlphabets = "^[a-zA-Z ]*$";
    public const string Alphanumeric = "^[a-zA-Z0-9 ]*$";
    public const string Numeric = "^[0-9]*$";
    public const string DecimalNumber = @"^\d+(\.\d{1,2})?$";
    public const string Email = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
    public const string PhoneNumber = @"^(?:\+91[\-\s]?|91[\-\s]?|0)?(?!([6-9])\1{9})[6-9]\d{9}$";
    public const string IndianLandlineNumber = @"^(?:\+91[\-\s]?|91[\-\s]?|0)?[1-5]\d{9,10}$";
    public const string InternationalPhoneNumber = @"^\+(?:[0-9] ?){6,14}[0-9]$";
    public const string Year = @"^\d{4}-\d{4}$";
    public const string pin = @"^\d{6}$";
    public const string pinCode = @"^(?!([0-9])\1{5})[1-9][0-9]{5}$";
    public const string IndianPhoneNumber = @"^(?:\+91|0)?[0-9]\d{9}$";
    public const string EmailId = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
    public const string ZipCode = @"^\d{5}(-\d{4})?$";
    public const string Password = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$";
    public const string Date = @"^\d{4}-\d{2}-\d{2}$"; // YYYY-MM-DD format
    public const string Time = @"^(?:[01]\d|2[0-3]):[0-5]\d$"; // HH:MM 24-hour format
    public const string IPv4 = @"^(25[0-5]|2[0-4]\d|[01]?\d\d?)\.(25[0-5]|2[0-4]\d|[01]?\d\d?)\.(25[0-5]|2[0-4]\d|[01]?\d\d?)\.(25[0-5]|2[0-4]\d|[01]?\d\d?)$";
    public const string IPv6 = @"^(([0-9a-fA-F]{1,4}:){7}([0-9a-fA-F]{1,4}|:)|(([0-9a-fA-F]{1,4}:){1,7}:)|(([0-9a-fA-F]{1,4}:){1,6}:[0-9a-fA-F]{1,4})|(([0-9a-fA-F]{1,4}:){1,5}(:[0-9a-fA-F]{1,4}){1,2})|(([0-9a-fA-F]{1,4}:){1,4}(:[0-9a-fA-F]{1,4}){1,3})|(([0-9a-fA-F]{1,4}:){1,3}(:[0-9a-fA-F]{1,4}){1,4})|(([0-9a-fA-F]{1,4}:){1,2}(:[0-9a-fA-F]{1,4}){1,5})|([0-9a-fA-F]{1,4}:((:[0-9a-fA-F]{1,4}){1,6}))|(:((:[0-9a-fA-F]{1,4}){1,7}|:)))(%.+)?$";
    public const string HexColor = @"^#?([a-fA-F0-9]{6}|[a-fA-F0-9]{3})$";
    public const string CreditCard = @"^(?:4[0-9]{12}(?:[0-9]{3})?|5[1-5][0-9]{14}|3[47][0-9]{13}|3(?:0[0-5]|[68][0-9])[0-9]{11}|6(?:011|5[0-9]{2})[0-9]{12}|(?:2131|1800|35\d{3})\d{11})$";
    public const string SocialSecurityNumber = @"^(?!666|000|9\d{2})\d{3}-(?!00)\d{2}-(?!0{4})\d{4}$";
    public const string MACAddress = @"^([0-9A-Fa-f]{2}[:-]){5}([0-9A-Fa-f]{2})$";
    public const string UUID = @"^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$";
    public const string HTMLTag = @"<[^>]+>";
    public const string BloodGroup=@"^(A|B|AB|O)[+-]$";
    public const string VahicleNumber=@"^[A-Za-z]{2}[0-9]{2}[A-Z]{1,2}[0-9]{4}$"; // Example: MH01AB1234
    public const string AadharNumber = @"^[0-9]{12}$"; // Example: 1234 5678 9123
    public const string Grade = @"^[A-F][+-]?$";
    public const string PenNo = @"^[A-Z]{5}[0-9]{4}[A-Z]{1}$";
    public const string LicenseNo = @"^[A-Z]{2}[0-9]{13}$";
    public const string DateRegex = @"^(0[1-9]|[12][0-9]|3[01])/(0[1-9]|1[0-2])/\d{4}$";
    public const string CountryCode = @"^[+][0-9]{2}";
    public const string GstNo = @"^[0-9]{2}[A-Za-z]{5}[0-9]{4}[A-Za-z]{1}[A-Za-z0-9]{1}Z[A-Za-z0-9]{1}$";
    public const string DescriptionRegex = "^.{0,100}$";

    // Add more as needed errors messages, etc.
    public const string OnlyAlphabetsError = "Only Alphabets are allowed";
    public const string AlphanumericError = "Only Alphanumeric are allowed";
    public const string EmailError = "Invalid Email Address";
    public const string NumericError = "Only Numeric values are allowed";
    public const string PhoneNumberError = "Invalid Phone Number";
    public const string YearError = "Invalid Year Format (e.g., 2023-2024)";
    public const string ZipCodeError = "Invalid Zip Code";
    public const string PasswordError = "Password must be at least 8 characters long and include uppercase, lowercase, number, and special character.(e.g.,Scanid@123)";
    public const string DateError = "Invalid Date Format (YYYY-MM-DD)";
    public const string pinError = "Invalid Pin Code";
    public const string IndianPhoneNumberError = "Invalid Indian Phone Number";
    public const string EmailIdError = "Invalid Email Address";
    public const string BloodGroupError = "Invalid Blood Group (e.g., A+, O-)";
    public const string VahicleNumberError = "Invalid Vehicle Number (e.g., MH01AB1234)";
    public const string AadharNumberError = "Invalid Aadhar Number (e.g., 1234 5678 9123)";
    public const string GradeError = "Invalid Grade should be A, B, C, D, or F (with optional + or -)";
    public const string PanNoError = "Invalid Pan Card Number (e.g,AAAAA1234A)";
    public const string LicenseError = "Invalid License Number (e.g, AA1212341234567)";
    public const string CountryCodeError = "Invalid Country Code (e.g +91)";
    public const string GstNoError = "Invalid GST No (e.g 27AAAPL1234C1Z5) ";
    public const string DescriptionLength = "You reached max length";


}

