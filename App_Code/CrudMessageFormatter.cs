using System;
using System.Data.OracleClient;
using System.Text.RegularExpressions;

public static class CrudMessageFormatter
{
    public static string Format(Exception ex, string entityName, string action, string dependencyHint = null)
    {
        OracleException oracleEx = ex as OracleException;
        if (oracleEx == null && ex.InnerException is OracleException)
        {
            oracleEx = (OracleException)ex.InnerException;
        }

        if (oracleEx == null)
        {
            return "Unable to " + action + " the " + entityName + ". " + ex.Message;
        }

        switch (GetOracleCode(oracleEx))
        {
            case 1:
                return "Unable to " + action + " the " + entityName + " because a duplicate or unique value conflict exists.";
            case 1400:
                return "Unable to " + action + " the " + entityName + " because one or more required fields are empty.";
            case 1722:
                return "Unable to " + action + " the " + entityName + " because a numeric field contains invalid data.";
            case 1841:
            case 1843:
            case 1861:
                return "Unable to " + action + " the " + entityName + " because the date or time format is invalid.";
            case 2291:
                return "Unable to " + action + " the " + entityName + " because a related parent record was not found.";
            case 2292:
                return "Unable to " + action + " the " + entityName + " because related " + (dependencyHint ?? "records") + " still exist.";
            case 12899:
                return "Unable to " + action + " the " + entityName + " because one of the values is too long for the column.";
            default:
                return "Unable to " + action + " the " + entityName + ". " + oracleEx.Message;
        }
    }

    private static int GetOracleCode(OracleException oracleEx)
    {
        Match match = Regex.Match(oracleEx.Message ?? string.Empty, @"ORA-(\d{5})");
        if (match.Success)
        {
            int parsedCode;
            if (int.TryParse(match.Groups[1].Value, out parsedCode))
            {
                return parsedCode;
            }
        }

        return oracleEx.ErrorCode;
    }
}
