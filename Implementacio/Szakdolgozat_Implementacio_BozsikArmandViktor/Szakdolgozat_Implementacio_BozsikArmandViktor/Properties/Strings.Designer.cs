//------------------------------------------------------------------------------
// Strongly typed access to the user interface texts in Strings.resx
// (Hungarian, neutral) and Strings.en.resx (English).
// Written by hand so that XAML can use {x:Static p:Strings.Key};
// keep the property list in step with the .resx keys.
//------------------------------------------------------------------------------

namespace Szakdolgozat_Implementacio_BozsikArmandViktor.Properties
{
    using System.Globalization;
    using System.Resources;

    public static class Strings
    {
        private static ResourceManager resourceManager;

        public static ResourceManager ResourceManager
        {
            get
            {
                if (resourceManager == null)
                {
                    resourceManager = new ResourceManager(
                        "Szakdolgozat_Implementacio_BozsikArmandViktor.Properties.Strings",
                        typeof(Strings).Assembly);
                }
                return resourceManager;
            }
        }

        /// <summary>Culture used for lookups; null means CurrentUICulture.</summary>
        public static CultureInfo Culture { get; set; }

        private static string Get(string name)
        {
            return ResourceManager.GetString(name, Culture);
        }

        /// <summary>Author administration</summary>
        public static string AuthorAdminTitle { get { return Get("AuthorAdminTitle"); } }

        /// <summary>User</summary>
        public static string User { get { return Get("User"); } }

        /// <summary>Book</summary>
        public static string Book { get { return Get("Book"); } }

        /// <summary>Author</summary>
        public static string Author { get { return Get("Author"); } }

        /// <summary>Modify</summary>
        public static string Modify { get { return Get("Modify"); } }

        /// <summary>Delete</summary>
        public static string Delete { get { return Get("Delete"); } }

        /// <summary>Add</summary>
        public static string Add { get { return Get("Add"); } }

        /// <summary>&lt;&lt;Back</summary>
        public static string Back { get { return Get("Back"); } }

        /// <summary>&lt;&lt; Back</summary>
        public static string BackSpaced { get { return Get("BackSpaced"); } }

        /// <summary>User administration</summary>
        public static string UserAdminTitle { get { return Get("UserAdminTitle"); } }

        /// <summary>Add administrator</summary>
        public static string AddAdministrator { get { return Get("AddAdministrator"); } }

        /// <summary>Manage user</summary>
        public static string ManageUser { get { return Get("ManageUser"); } }

        /// <summary>The user's purchases</summary>
        public static string UserPurchasesList { get { return Get("UserPurchasesList"); } }

        /// <summary>The user's invoices</summary>
        public static string UserInvoicesList { get { return Get("UserInvoicesList"); } }

        /// <summary>Family name:</summary>
        public static string FamilyNameLabel { get { return Get("FamilyNameLabel"); } }

        /// <summary>Email:</summary>
        public static string EmailLabel { get { return Get("EmailLabel"); } }

        /// <summary>City:</summary>
        public static string CityLabel { get { return Get("CityLabel"); } }

        /// <summary>First name:</summary>
        public static string FirstNameLabel { get { return Get("FirstNameLabel"); } }

        /// <summary>Phone number:</summary>
        public static string PhoneLabel { get { return Get("PhoneLabel"); } }

        /// <summary>Street:</summary>
        public static string StreetLabel { get { return Get("StreetLabel"); } }

        /// <summary>Middle name:</summary>
        public static string MiddleNameLabel { get { return Get("MiddleNameLabel"); } }

        /// <summary>Subscribe to the newsletter?</summary>
        public static string NewsletterQuestion { get { return Get("NewsletterQuestion"); } }

        /// <summary>House number:</summary>
        public static string HouseNumberLabel { get { return Get("HouseNumberLabel"); } }

        /// <summary>Username:</summary>
        public static string UsernameLabel { get { return Get("UsernameLabel"); } }

        /// <summary>Password:</summary>
        public static string PasswordLabel { get { return Get("PasswordLabel"); } }

        /// <summary>Confirm password:</summary>
        public static string ConfirmPasswordLabel { get { return Get("ConfirmPasswordLabel"); } }

        /// <summary>Date of birth:</summary>
        public static string DateOfBirthLabel { get { return Get("DateOfBirthLabel"); } }

        /// <summary>Name day:</summary>
        public static string NameDayLabel { get { return Get("NameDayLabel"); } }

        /// <summary>Newsletter</summary>
        public static string Newsletter { get { return Get("Newsletter"); } }

        /// <summary>Popular science</summary>
        public static string InterestPopularScience { get { return Get("InterestPopularScience"); } }

        /// <summary>Computing</summary>
        public static string InterestComputing { get { return Get("InterestComputing"); } }

        /// <summary>Literature</summary>
        public static string InterestLiterature { get { return Get("InterestLiterature"); } }

        /// <summary>History and humanity</summary>
        public static string InterestHistory { get { return Get("InterestHistory"); } }

        /// <summary>Classical sciences</summary>
        public static string InterestClassics { get { return Get("InterestClassics"); } }

        /// <summary>Education</summary>
        public static string InterestEducation { get { return Get("InterestEducation"); } }

        /// <summary>Interests</summary>
        public static string Interests { get { return Get("Interests"); } }

        /// <summary>Select at least one item!</summary>
        public static string SelectOneItem { get { return Get("SelectOneItem"); } }

        /// <summary>Forgotten your password? Request a new one here!</summary>
        public static string ForgottenPasswordTitle { get { return Get("ForgottenPasswordTitle"); } }

        /// <summary>Your registered username:</summary>
        public static string RegisteredUsernameLabel { get { return Get("RegisteredUsernameLabel"); } }

        /// <summary>Send me a new password!</summary>
        public static string RequestPassword { get { return Get("RequestPassword"); } }

        /// <summary>Book administration</summary>
        public static string BookAdminTitle { get { return Get("BookAdminTitle"); } }

        /// <summary>Change password</summary>
        public static string ChangePassword { get { return Get("ChangePassword"); } }

        /// <summary>Recommended books</summary>
        public static string RecommendedBooks { get { return Get("RecommendedBooks"); } }

        /// <summary>User data</summary>
        public static string UserData { get { return Get("UserData"); } }

        /// <summary>Need help?</summary>
        public static string NeedHelp { get { return Get("NeedHelp"); } }

        /// <summary>Purchases</summary>
        public static string Purchases { get { return Get("Purchases"); } }

        /// <summary>Latest books</summary>
        public static string LatestBooks { get { return Get("LatestBooks"); } }

        /// <summary>User details</summary>
        public static string UserDetailsTitle { get { return Get("UserDetailsTitle"); } }

        /// <summary>Update details</summary>
        public static string UpdateDetails { get { return Get("UpdateDetails"); } }

        /// <summary>View purchases</summary>
        public static string ViewPurchases { get { return Get("ViewPurchases"); } }

        /// <summary>Main window (Administrator)</summary>
        public static string AdminMainTitle { get { return Get("AdminMainTitle"); } }

        /// <summary>Log out</summary>
        public static string LogOut { get { return Get("LogOut"); } }

        /// <summary>Statistics</summary>
        public static string Statistics { get { return Get("Statistics"); } }

        /// <summary>Showing statistics</summary>
        public static string StatisticsTooltipTitle { get { return Get("StatisticsTooltipTitle"); } }

        /// <summary>Move the mouse pointer over a chart to see its explanation.</summary>
        public static string StatisticsTooltipText { get { return Get("StatisticsTooltipText"); } }

        /// <summary>Books by language:</summary>
        public static string BooksByLanguage { get { return Get("BooksByLanguage"); } }

        /// <summary>Registered users</summary>
        public static string RegisteredUserAxis { get { return Get("RegisteredUserAxis"); } }

        /// <summary>Time in operation</summary>
        public static string OperatingTimeAxis { get { return Get("OperatingTimeAxis"); } }

        /// <summary>Number of registered users:</summary>
        public static string RegisteredUserCount { get { return Get("RegisteredUserCount"); } }

        /// <summary>Visits:</summary>
        public static string Visits { get { return Get("Visits"); } }

        /// <summary>Contact</summary>
        public static string ContactTitle { get { return Get("ContactTitle"); } }

        /// <summary>Name:</summary>
        public static string NameLabel { get { return Get("NameLabel"); } }

        /// <summary>E-mail:</summary>
        public static string EMailLabel { get { return Get("EMailLabel"); } }

        /// <summary>Message:</summary>
        public static string MessageLabel { get { return Get("MessageLabel"); } }

        /// <summary>Send</summary>
        public static string Send { get { return Get("Send"); } }

        /// <summary>Like us on Facebook!</summary>
        public static string LikeOnFacebook { get { return Get("LikeOnFacebook"); } }

        /// <summary>Follow us on Twitter!</summary>
        public static string FollowOnTwitter { get { return Get("FollowOnTwitter"); } }

        /// <summary>Registration</summary>
        public static string Registration { get { return Get("Registration"); } }

        /// <summary>Create user</summary>
        public static string CreateUser { get { return Get("CreateUser"); } }

        /// <summary>Email address:</summary>
        public static string EmailAddressLabel { get { return Get("EmailAddressLabel"); } }

        /// <summary>A landline or a mobile number is fine.</summary>
        public static string PhoneTooltip { get { return Get("PhoneTooltip"); } }

        /// <summary>Tick the box to subscribe to our newsletter, which will start later.</summary>
        public static string NewsletterTooltip { get { return Get("NewsletterTooltip"); } }

        /// <summary>The two passwords must match!</summary>
        public static string PasswordsMustMatch { get { return Get("PasswordsMustMatch"); } }

        /// <summary>Password requirements:</summary>
        public static string PasswordRulesTitle { get { return Get("PasswordRulesTitle"); } }

        /// <summary>- At least 8 characters long</summary>
        public static string PasswordRuleLength8 { get { return Get("PasswordRuleLength8"); } }

        /// <summary>- At least one capital letter (A-Z)</summary>
        public static string PasswordRuleCapital { get { return Get("PasswordRuleCapital"); } }

        /// <summary>- At least one digit (0-9)</summary>
        public static string PasswordRuleDigit { get { return Get("PasswordRuleDigit"); } }

        /// <summary>Main window</summary>
        public static string MainWindowTitle { get { return Get("MainWindowTitle"); } }

        /// <summary>Continue to the e-invoice</summary>
        public static string ContinueToInvoice { get { return Get("ContinueToInvoice"); } }

        /// <summary>Year of publication</summary>
        public static string ColumnPublicationYear { get { return Get("ColumnPublicationYear"); } }

        /// <summary>Publisher</summary>
        public static string ColumnPublisher { get { return Get("ColumnPublisher"); } }

        /// <summary>Pages</summary>
        public static string ColumnPages { get { return Get("ColumnPages"); } }

        /// <summary>File size</summary>
        public static string ColumnFileSize { get { return Get("ColumnFileSize"); } }

        /// <summary>Price</summary>
        public static string ColumnPrice { get { return Get("ColumnPrice"); } }

        /// <summary>Genre</summary>
        public static string ColumnGenre { get { return Get("ColumnGenre"); } }

        /// <summary>Subgenre</summary>
        public static string ColumnSubgenre { get { return Get("ColumnSubgenre"); } }

        /// <summary>Language</summary>
        public static string ColumnLanguage { get { return Get("ColumnLanguage"); } }

        /// <summary>Title</summary>
        public static string ColumnTitle { get { return Get("ColumnTitle"); } }

        /// <summary>Add to basket &gt;&gt;</summary>
        public static string AddToBasket { get { return Get("AddToBasket"); } }

        /// <summary>&lt;&lt; Remove from basket</summary>
        public static string RemoveFromBasket { get { return Get("RemoveFromBasket"); } }

        /// <summary>Search</summary>
        public static string Search { get { return Get("Search"); } }

        /// <summary>Issue e-invoice</summary>
        public static string IssueInvoiceTitle { get { return Get("IssueInvoiceTitle"); } }

        /// <summary>I have read and understood the General Terms and Conditions and I accept them.</summary>
        public static string AcceptTerms { get { return Get("AcceptTerms"); } }

        /// <summary>I have read and understood the Privacy Notice and I accept it.</summary>
        public static string AcceptPrivacy { get { return Get("AcceptPrivacy"); } }

        /// <summary>Request e-invoice</summary>
        public static string RequestInvoice { get { return Get("RequestInvoice"); } }

        /// <summary>On this page you can review the items you have bought. They will appear on the e-invoice:</summary>
        public static string InvoicePageIntro { get { return Get("InvoicePageIntro"); } }

        /// <summary>Welcome to my bookshop!</summary>
        public static string WelcomeTitle { get { return Get("WelcomeTitle"); } }

        /// <summary>Log in</summary>
        public static string LogIn { get { return Get("LogIn"); } }

        /// <summary>Forgotten your password?</summary>
        public static string ForgottenPassword { get { return Get("ForgottenPassword"); } }

        /// <summary>If you have not registered yet, you can do it quickly and easily with the button below. Registration creates your customer profile, so you can browse the catalogue and buy books. You can also join the loyalty programme.</summary>
        public static string RegistrationIntro { get { return Get("RegistrationIntro"); } }

        /// <summary>Author updated.</summary>
        public static string AuthorUpdated { get { return Get("AuthorUpdated"); } }

        /// <summary>Invalid data!</summary>
        public static string InvalidData { get { return Get("InvalidData"); } }

        /// <summary>ERROR!</summary>
        public static string Error { get { return Get("Error"); } }

        /// <summary>Author deleted.</summary>
        public static string AuthorDeleted { get { return Get("AuthorDeleted"); } }

        /// <summary>Author added.</summary>
        public static string AuthorAdded { get { return Get("AuthorAdded"); } }

        /// <summary>User updated.</summary>
        public static string UserUpdated { get { return Get("UserUpdated"); } }

        /// <summary>User deleted.</summary>
        public static string UserDeleted { get { return Get("UserDeleted"); } }

        /// <summary>The passwords do not match!</summary>
        public static string PasswordsDoNotMatch { get { return Get("PasswordsDoNotMatch"); } }

        /// <summary>Invalid passwords!</summary>
        public static string PasswordsInvalidTitle { get { return Get("PasswordsInvalidTitle"); } }

        /// <summary>The new password is shorter than 16 characters!</summary>
        public static string NewPasswordShorterThan16 { get { return Get("NewPasswordShorterThan16"); } }

        /// <summary>Invalid new password!</summary>
        public static string NewPasswordInvalidTitle { get { return Get("NewPasswordInvalidTitle"); } }

        /// <summary>The new password could not be confirmed because it is shorter than 16 characters!</summary>
        public static string ConfirmationShorterThan16 { get { return Get("ConfirmationShorterThan16"); } }

        /// <summary>Invalid password confirmation!</summary>
        public static string ConfirmationInvalidTitle { get { return Get("ConfirmationInvalidTitle"); } }

        /// <summary>The new password contains no capital letter! (e.g. A, B, C, D, E, F, G, H)</summary>
        public static string NewPasswordNoCapital { get { return Get("NewPasswordNoCapital"); } }

        /// <summary>The new password contains no digit! (e.g. 1, 2, 3, 4, 5, 6, 7, 8)</summary>
        public static string NewPasswordNoDigit { get { return Get("NewPasswordNoDigit"); } }

        /// <summary>The username contains a capital letter! (e.g. A, B, C, D, E, F, G, H)</summary>
        public static string UsernameHasCapital { get { return Get("UsernameHasCapital"); } }

        /// <summary>Invalid username!</summary>
        public static string UsernameInvalidTitle { get { return Get("UsernameInvalidTitle"); } }

        /// <summary>The username is shorter than 3 characters!</summary>
        public static string UsernameShorterThan3 { get { return Get("UsernameShorterThan3"); } }

        /// <summary>The house number is not in an allowed format!</summary>
        public static string HouseNumberFormat { get { return Get("HouseNumberFormat"); } }

        /// <summary>Invalid house number!</summary>
        public static string HouseNumberInvalidTitle { get { return Get("HouseNumberInvalidTitle"); } }

        /// <summary>The new administrator has been added to the system.</summary>
        public static string AdministratorAdded { get { return Get("AdministratorAdded"); } }

        /// <summary>Errors were found while registering the administrator. Please check and correct the employee's data, then submit the form again.</summary>
        public static string AdministratorRegistrationErrors { get { return Get("AdministratorRegistrationErrors"); } }

        /// <summary>Information</summary>
        public static string Information { get { return Get("Information"); } }

        /// <summary>This username is already registered in our system!</summary>
        public static string UsernameTaken { get { return Get("UsernameTaken"); } }

        /// <summary>Username not available!</summary>
        public static string UsernameTakenTitle { get { return Get("UsernameTakenTitle"); } }

        /// <summary>This user has no invoice yet.</summary>
        public static string UserHasNoInvoice { get { return Get("UserHasNoInvoice"); } }

        /// <summary>This user has not bought anything yet.</summary>
        public static string UserHasNoPurchase { get { return Get("UserHasNoPurchase"); } }

        /// <summary>The previously selected item has changed!</summary>
        public static string SelectionChanged { get { return Get("SelectionChanged"); } }

        /// <summary>Please select an item!</summary>
        public static string PleaseSelectItem { get { return Get("PleaseSelectItem"); } }

        /// <summary>Welcome, </summary>
        public static string GreetingPrefix { get { return Get("GreetingPrefix"); } }

        /// <summary>Hungarian</summary>
        public static string ChartHungarian { get { return Get("ChartHungarian"); } }

        /// <summary>Foreign-language</summary>
        public static string ChartForeignLanguage { get { return Get("ChartForeignLanguage"); } }

        /// <summary>Number of visits</summary>
        public static string ChartVisitCount { get { return Get("ChartVisitCount"); } }

        /// <summary>The new password is shorter than 8 characters!</summary>
        public static string NewPasswordShorterThan8 { get { return Get("NewPasswordShorterThan8"); } }

        /// <summary>The new password could not be confirmed because it is shorter than 8 characters!</summary>
        public static string ConfirmationShorterThan8 { get { return Get("ConfirmationShorterThan8"); } }

        /// <summary>You have registered successfully! You will now be taken back to the start page, where you can log in with your details.</summary>
        public static string RegistrationSucceeded { get { return Get("RegistrationSucceeded"); } }

        /// <summary>Errors were found in your registration request. Please check and correct your data, then submit the form again.</summary>
        public static string RegistrationErrors { get { return Get("RegistrationErrors"); } }

        /// <summary>Items updated.</summary>
        public static string ItemsUpdated { get { return Get("ItemsUpdated"); } }

        /// <summary>A product with this ISBN already exists, so the update has been discarded!</summary>
        public static string IsbnExistsUpdateDiscarded { get { return Get("IsbnExistsUpdateDiscarded"); } }

        /// <summary>Items deleted.</summary>
        public static string ItemsDeleted { get { return Get("ItemsDeleted"); } }

        /// <summary>The book already belongs to one or more users, so it cannot be deleted!</summary>
        public static string BookOwnedCannotDelete { get { return Get("BookOwnedCannotDelete"); } }

        /// <summary>Warning!</summary>
        public static string WarningExcl { get { return Get("WarningExcl"); } }

        /// <summary>Items added.</summary>
        public static string ItemsAdded { get { return Get("ItemsAdded"); } }

        /// <summary>A product with this ISBN already exists!</summary>
        public static string IsbnExists { get { return Get("IsbnExists"); } }

        /// <summary>User not found!</summary>
        public static string UserNotFound { get { return Get("UserNotFound"); } }

        /// <summary>An unexpected error occurred!</summary>
        public static string UnexpectedError { get { return Get("UnexpectedError"); } }

        /// <summary>Unexpected error!</summary>
        public static string UnexpectedErrorTitle { get { return Get("UnexpectedErrorTitle"); } }

        /// <summary>Your password has been replaced with a generated temporary password, which has been sent to your registered e-mail address. Please change it after your first login under [User details].</summary>
        public static string TemporaryPasswordSent { get { return Get("TemporaryPasswordSent"); } }

        /// <summary>Your details have been updated.</summary>
        public static string DetailsUpdated { get { return Get("DetailsUpdated"); } }

        /// <summary>Your message has been sent to our staff.</summary>
        public static string MessageSent { get { return Get("MessageSent"); } }

        /// <summary>The item has been added to your basket.</summary>
        public static string AddedToBasket { get { return Get("AddedToBasket"); } }

        /// <summary>Thank you!</summary>
        public static string ThankYou { get { return Get("ThankYou"); } }

        /// <summary>You have already bought the selected e-book!</summary>
        public static string AlreadyBought { get { return Get("AlreadyBought"); } }

        /// <summary>Warning</summary>
        public static string Warning { get { return Get("Warning"); } }

        /// <summary>The item has been removed from your basket.</summary>
        public static string RemovedFromBasket { get { return Get("RemovedFromBasket"); } }

        /// <summary>Confirmation</summary>
        public static string Confirmation { get { return Get("Confirmation"); } }

        /// <summary>You are a member of the loyalty programme.</summary>
        public static string LoyaltyMember { get { return Get("LoyaltyMember"); } }

        /// <summary>You are not yet a member of our loyalty programme.</summary>
        public static string LoyaltyNotMember { get { return Get("LoyaltyNotMember"); } }

        /// <summary>Purchase successful! You can get the e-invoice for your order on the next page.</summary>
        public static string PurchaseSucceeded { get { return Get("PurchaseSucceeded"); } }

        /// <summary>Choose where and under which name to save the PDF e-invoice</summary>
        public static string SaveInvoiceDialogTitle { get { return Get("SaveInvoiceDialogTitle"); } }

        /// <summary>Error! The item list is empty!</summary>
        public static string EmptyItemList { get { return Get("EmptyItemList"); } }

        /// <summary>Your invoice has been saved under the chosen name and sent to your registered e-mail address.</summary>
        public static string InvoiceSavedAndSent { get { return Get("InvoiceSavedAndSent"); } }
    }
}
