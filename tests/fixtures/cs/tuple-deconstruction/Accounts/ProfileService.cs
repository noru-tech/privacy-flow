namespace Shop.Accounts;

// Deconstruction into new locals, `var (a, b) = t;` and `var (a, (b, _)) = t;`: each name holds
// what the tuple holds.
public class ProfileService(ILogger<ProfileService> logger)
{
    private static (string, string) Find(Account account)
    {
        var email = account.Email;
        return (email, account.Id);
    }

    public void OnLogin(Account account)
    {
        var (email, id) = Find(account);
        logger.LogInformation("login {Email}", email); // expect: PF001
        var (key, (mail, _)) = (id, Find(account));
        logger.LogInformation("again {Email}", mail); // expect: PF001
    }
}
