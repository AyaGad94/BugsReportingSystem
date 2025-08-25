using AutoMapper;
using BRS.BLL.Interfaces;
using BRS.DAL.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.Services.Auth
{
    public class TokenBlacklistService : ITokenBlacklistService
    {
        private readonly ConcurrentDictionary<string, DateTime> _blacklistedTokens = new();
        private readonly Timer _cleanupTimer;
        public TokenBlacklistService()
        {
            _cleanupTimer = new Timer(_ => CleanupExpiredTokens(), null, TimeSpan.Zero, TimeSpan.FromHours(1));
        }
        ///*** Token Black list Service ***///
        public void BlacklistToken(string token, DateTime expiry)
        {
            if (!string.IsNullOrEmpty(token))
            {
                //_blacklistedTokens.TryAdd(token, expiry);
                var added = _blacklistedTokens.TryAdd(token, expiry);
                Console.WriteLine($"[BLACKLIST] Token {(added ? "added to" : "already in")} blacklist. Expiry: {expiry}");
                Console.WriteLine($"[BLACKLIST] Current blacklist count: {_blacklistedTokens.Count}");
            }
        }

        public bool IsBlacklisted(string token)
        {
            if (string.IsNullOrEmpty(token))
                return false;

            //return _blacklistedTokens.ContainsKey(token);
            var isBlacklisted = _blacklistedTokens.ContainsKey(token);
            Console.WriteLine($"[BLACKLIST] Checking token: {token.Substring(0, Math.Min(20, token.Length))}... IsBlacklisted: {isBlacklisted}");
            Console.WriteLine($"[BLACKLIST] Current blacklist contents:");
            foreach (var kvp in _blacklistedTokens)
            {
                Console.WriteLine($"[BLACKLIST]   {kvp.Key.Substring(0, Math.Min(20, kvp.Key.Length))}... -> {kvp.Value}");
            }
            return isBlacklisted;
        }

        public void CleanupExpiredTokens()
        {
            var now = DateTime.UtcNow;

            foreach (var token in _blacklistedTokens.Where(p => p.Value < now).Select(p => p.Key).ToList())
            {
                _blacklistedTokens.TryRemove(token, out _);
            }
        }
    }
}
