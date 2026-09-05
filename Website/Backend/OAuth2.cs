using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Webserver.Backend
{
    public class OAuth2
    {
        Database D = new Database();
        public async Task SaveAuthCode(string code, int userId, string clientId, DateTime expiresAt)
        {
            string sql = "INSERT INTO authorization_codes " +
                         "(code, user_id, client_id, expires_at) " +
                         "VALUES (@code, CAST(@user_id AS INTEGER), @client_id, CAST(@expires_at AS TIMESTAMP WITH TIME ZONE))";
            await D.ExecuteCommand(sql,
                new[] { "code", "user_id", "client_id", "expires_at" },
                new string?[] { code, userId.ToString(), clientId, expiresAt.ToString("o") });
        }

        public async Task<int> VerifyAndConsumeAuthCode(string code)
        {
            string selectSql = "SELECT user_id FROM authorization_codes " +
                               "WHERE code = @code AND consumed = FALSE AND expires_at > NOW()";

            var result = await D.ExecuteCommandWithReturn(
                selectSql,
                new[] { "code" },
                new[] { code });

            if (string.IsNullOrEmpty(result))
                return 0;

            int userId = int.TryParse(result, out var uid) ? uid : 0;
            if (userId == 0) return 0;

            string updateSql = "UPDATE authorization_codes SET consumed = TRUE WHERE code = @code";
            await D.ExecuteCommand(updateSql, new[] { "code" }, new string?[] { code });

            return userId;
        }

        public async Task<int> ValidateAccessToken(string accessToken)
        {
            string sql = "SELECT user_id FROM access_tokens " +
                         "WHERE token = @token";
            var result = await D.ExecuteCommandWithReturn(
                sql,
                new[] { "token" },
                new[] { accessToken });
            return int.TryParse(result, out var uid) ? uid : 0;
            // the plan changes, access tokens will be used as cookies.
            // if someone decodes the http request or peeks at it, its over for you.
            // classical security over obscurity. why not use regular cookies?
            /*var newExpiresAt = DateTime.UtcNow.AddHours(24);

            string updateSql = "UPDATE access_tokens SET expires_at = @expires_at WHERE token = @token";

            await D.ExecuteCommand(updateSql,
                new[] { "expires_at", "token" },
                new[] { newExpiresAt.ToString("o"), accessToken });*/
        }

        public async Task<int?> ConsumeAuthCode(string code)
        {
            string selectSql = "SELECT user_id FROM authorization_codes " +
                               "WHERE code = @code AND consumed = FALSE AND expires_at > NOW()";
            var result = await D.ExecuteCommandWithReturn(
                selectSql,
                new[] { "code" },
                new[] { code });
            if (string.IsNullOrEmpty(result)) return null;

            string updateSql = "UPDATE authorization_codes SET consumed = TRUE WHERE code = @code";
            await D.ExecuteCommand(updateSql, new[] { "code" }, new string?[] { code });

            return int.TryParse(result, out var uid) ? uid : null;
        }

        public async Task SaveAccessToken(string accessToken, int userId, string clientId, DateTime expiresAt)
        {
            string sql = "INSERT INTO access_tokens " +
                         "(token, user_id, client_id, expires_at) " +
                         "VALUES (@token, CAST(@user_id AS INTEGER), @client_id, CAST(@expires_at AS TIMESTAMP WITH TIME ZONE))";
            await D.ExecuteCommand(sql,
                new[] { "token", "user_id", "client_id", "expires_at" },
                new string?[] { accessToken, userId.ToString(), clientId, expiresAt.ToString("o") });
        }

        public async Task<string> SaveRefreshToken(int userId, string clientId)
        {
            var refreshToken = Hasher.GenerateUrlSafeCode(32);
            var expiresAt = DateTime.UtcNow.AddHours(24);
            string sql = "INSERT INTO refresh_tokens " +
                         "(token, user_id, client_id, expires_at) " +
                         "VALUES (@token, CAST(@user_id AS INTEGER), @client_id, CAST(@expires_at AS TIMESTAMP WITH TIME ZONE))";
            await D.ExecuteCommand(sql,
                new[] { "token", "user_id", "client_id", "expires_at" },
                new string?[] { refreshToken, userId.ToString(), clientId, expiresAt.ToString("o") });
            return refreshToken;
        }
    }
}
