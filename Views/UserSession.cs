// -----------------------------------------------------------------------------------------------
// Class Name: UserSession
// Description: This static class is used to store the Id of the user that is currently logged
//              into the app. This allows the user's Id to be accessed throughout the project
//              without needing to pass it around as a parameter.
// -----------------------------------------------------------------------------------------------

public static class UserSession
{
    public static long Id { get; set; }
}
