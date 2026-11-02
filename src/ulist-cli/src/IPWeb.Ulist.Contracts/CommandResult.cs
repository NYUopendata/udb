namespace IPWeb.Ulist.Contracts;
public sealed record CommandResult(string Status, string Command, string Message, bool Committed);
