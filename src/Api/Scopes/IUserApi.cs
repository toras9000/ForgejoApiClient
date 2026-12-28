namespace ForgejoApiClient.Api.Scopes;

/// <summary>user スコープのAPIインタフェース</summary>
public interface IUserApi : IApiScope
{
    #region Profile
    /// <summary>Get the authenticated user</summary>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>User</returns>
    [ForgejoEndpoint("GET", "/user", "Get the authenticated user")]
    public Task<User> GetMeAsync(CancellationToken cancelToken = default)
        => GetRequest("user", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.User, cancelToken);

    /// <summary>List all email addresses of the current user</summary>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>EmailList</returns>
    [ForgejoEndpoint("GET", "/user/emails", "List all email addresses of the current user")]
    public Task<Email[]> ListEmailsAsync(CancellationToken cancelToken = default)
        => GetRequest("user/emails", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.EmailArray, cancelToken);

    /// <summary>Add an email addresses to the current user&apos;s account</summary>
    /// <param name="options"></param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>EmailList</returns>
    [ForgejoEndpoint("POST", "/user/emails", "Add an email addresses to the current user's account")]
    public Task<Email[]> AddEmailAsync(CreateEmailOption options, CancellationToken cancelToken = default)
        => PostRequest("user/emails", options, ApiDataSerializerContext.Default.CreateEmailOption, cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.EmailArray, cancelToken);

    /// <summary>Delete email addresses from the current user&apos;s account</summary>
    /// <param name="options"></param>
    /// <param name="cancelToken">キャンセルトークン</param>
    [ForgejoEndpoint("DELETE", "/user/emails", "Delete email addresses from the current user's account")]
    public Task DeleteEmailAsync(DeleteEmailOption options, CancellationToken cancelToken = default)
        => DeleteRequest("user/emails", options, ApiDataSerializerContext.Default.DeleteEmailOption, cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.EmptyResult, cancelToken);

    /// <summary>Update avatar of the current user</summary>
    /// <param name="options"></param>
    /// <param name="cancelToken">キャンセルトークン</param>
    [ForgejoEndpoint("POST", "/user/avatar", "Update avatar of the current user")]
    public Task UpdateAvatarAsync(UpdateUserAvatarOption options, CancellationToken cancelToken = default)
        => PostRequest("user/avatar", options, ApiDataSerializerContext.Default.UpdateUserAvatarOption, cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.EmptyResult, cancelToken);

    /// <summary>Delete avatar of the current user. It will be replaced by a default one</summary>
    /// <param name="cancelToken">キャンセルトークン</param>
    [ForgejoEndpoint("DELETE", "/user/avatar", "Delete avatar of the current user. It will be replaced by a default one")]
    public Task DeleteAvatarAsync(CancellationToken cancelToken = default)
        => DeleteRequest("user/avatar", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.EmptyResult, cancelToken);

    /// <summary>Get current user&apos;s account settings</summary>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>UserSettings</returns>
    [ForgejoEndpoint("GET", "/user/settings", "Get current user's account settings")]
    public Task<UserSettings> GetSettingsAsync(CancellationToken cancelToken = default)
        => GetRequest("user/settings", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.UserSettings, cancelToken);

    /// <summary>Update settings in current user&apos;s account</summary>
    /// <param name="options"></param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>UserSettings</returns>
    [ForgejoEndpoint("PATCH", "/user/settings", "Update settings in current user's account")]
    public Task<UserSettings> UpdateSettingsAsync(UserSettingsOptions options, CancellationToken cancelToken = default)
        => PatchRequest("user/settings", options, ApiDataSerializerContext.Default.UserSettingsOptions, cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.UserSettings, cancelToken);

    /// <summary>List all the teams a user belongs to</summary>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>TeamList</returns>
    [ForgejoEndpoint("GET", "/user/teams", "List all the teams a user belongs to")]
    public Task<Team[]> ListTeamsAsync(PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest("user/teams".WithQuery().Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.TeamArray, cancelToken);

    /// <summary>List a user&apos;s activity feeds</summary>
    /// <param name="username">username of user</param>
    /// <param name="only_performed_by">if true, only show actions performed by the requested user</param>
    /// <param name="date">the date of the activities to be found</param>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>ActivityFeedsList</returns>
    [ForgejoEndpoint("GET", "/users/{username}/activities/feeds", "List a user's activity feeds")]
    public Task<Activity[]> ListUserActivitiesAsync(string username, bool? only_performed_by = default, DateTimeOffset? date = default, PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest($"users/{username}/activities/feeds".WithQuery().Param(only_performed_by).Param(date).Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.ActivityArray, cancelToken);

    /// <summary>Get a user&apos;s heatmap</summary>
    /// <param name="username">username of user to get</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>UserHeatmapData</returns>
    [ForgejoEndpoint("GET", "/users/{username}/heatmap", "Get a user's heatmap")]
    public Task<UserHeatmapData[]> ListUserHeatmapAsync(string username, CancellationToken cancelToken = default)
        => GetRequest($"users/{username}/heatmap", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.UserHeatmapDataArray, cancelToken);
    #endregion

    #region Social
    /// <summary>List the authenticated user&apos;s blocked users</summary>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>BlockedUserList</returns>
    [ForgejoEndpoint("GET", "/user/list_blocked", "List the authenticated user's blocked users")]
    public Task<BlockedUser[]> ListBlockedUsersAsync(PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest("user/list_blocked".WithQuery().Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.BlockedUserArray, cancelToken);

    /// <summary>Blocks a user from the doer</summary>
    /// <param name="username">username of the user</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    [ForgejoEndpoint("PUT", "/user/block/{username}", "Blocks a user from the doer")]
    public Task BlockUserAsync(string username, CancellationToken cancelToken = default)
        => PutRequest($"user/block/{username}", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.EmptyResult, cancelToken);

    /// <summary>Unblocks a user from the doer</summary>
    /// <param name="username">username of the user</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    [ForgejoEndpoint("PUT", "/user/unblock/{username}", "Unblocks a user from the doer")]
    public Task UnblockUserAsync(string username, CancellationToken cancelToken = default)
        => PutRequest($"user/unblock/{username}", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.EmptyResult, cancelToken);

    /// <summary>List the authenticated user&apos;s followers</summary>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>UserList</returns>
    [ForgejoEndpoint("GET", "/user/followers", "List the authenticated user's followers")]
    public Task<User[]> ListFollowerUsersAsync(PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest("user/followers".WithQuery().Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.UserArray, cancelToken);

    /// <summary>List the users that the authenticated user is following</summary>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>UserList</returns>
    [ForgejoEndpoint("GET", "/user/following", "List the users that the authenticated user is following")]
    public Task<User[]> ListFollowingUsersAsync(PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest("user/following".WithQuery().Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.UserArray, cancelToken);

    /// <summary>Check whether a user is followed by the authenticated user</summary>
    /// <param name="username">username of followed user</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    [ForgejoEndpoint("GET", "/user/following/{username}", "Check whether a user is followed by the authenticated user")]
    public Task<StatusCodeResult> CheckFollowingAsync(string username, CancellationToken cancelToken = default)
        => GetRequest($"user/following/{username}", cancelToken).StatusResponseAsync(cancelToken);

    /// <summary>Follow a user</summary>
    /// <param name="username">username of user to follow</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    [ForgejoEndpoint("PUT", "/user/following/{username}", "Follow a user")]
    public Task FollowUserAsync(string username, CancellationToken cancelToken = default)
        => PutRequest($"user/following/{username}", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.EmptyResult, cancelToken);

    /// <summary>Unfollow a user</summary>
    /// <param name="username">username of user to unfollow</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    [ForgejoEndpoint("DELETE", "/user/following/{username}", "Unfollow a user")]
    public Task UnfollowUserAsync(string username, CancellationToken cancelToken = default)
        => DeleteRequest($"user/following/{username}", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.EmptyResult, cancelToken);

    /// <summary>List the given user&apos;s followers</summary>
    /// <param name="username">username of user</param>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>UserList</returns>
    [ForgejoEndpoint("GET", "/users/{username}/followers", "List the given user's followers")]
    public Task<User[]> ListUserFollowersAsync(string username, PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest($"users/{username}/followers".WithQuery().Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.UserArray, cancelToken);

    /// <summary>List the users that the given user is following</summary>
    /// <param name="username">username of user</param>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>UserList</returns>
    [ForgejoEndpoint("GET", "/users/{username}/following", "List the users that the given user is following")]
    public Task<User[]> ListUserFollowingsAsync(string username, PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest($"users/{username}/following".WithQuery().Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.UserArray, cancelToken);

    /// <summary>Check if one user is following another user</summary>
    /// <param name="username">username of following user</param>
    /// <param name="target">username of followed user</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    [ForgejoEndpoint("GET", "/users/{username}/following/{target}", "Check if one user is following another user")]
    public Task<StatusCodeResult> CheckUserFollowingAsync(string username, string target, CancellationToken cancelToken = default)
        => GetRequest($"users/{username}/following/{target}", cancelToken).StatusResponseAsync(cancelToken);

    /// <summary>The repos that the authenticated user has starred</summary>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>RepositoryList</returns>
    [ForgejoEndpoint("GET", "/user/starred", "The repos that the authenticated user has starred")]
    public Task<Repository[]> ListStarredRepositoriesAsync(PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest("user/starred".WithQuery().Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.RepositoryArray, cancelToken);

    /// <summary>Whether the authenticated is starring the repo</summary>
    /// <param name="owner">owner of the repo</param>
    /// <param name="repo">name of the repo</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    [ForgejoEndpoint("GET", "/user/starred/{owner}/{repo}", "Whether the authenticated is starring the repo")]
    public Task<StatusCodeResult> CheckStarredAsync(string owner, string repo, CancellationToken cancelToken = default)
        => GetRequest($"user/starred/{owner}/{repo}", cancelToken).StatusResponseAsync(cancelToken);

    /// <summary>Star the given repo</summary>
    /// <param name="owner">owner of the repo to star</param>
    /// <param name="repo">name of the repo to star</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    [ForgejoEndpoint("PUT", "/user/starred/{owner}/{repo}", "Star the given repo")]
    public Task StarRepositoryAsync(string owner, string repo, CancellationToken cancelToken = default)
        => PutRequest($"user/starred/{owner}/{repo}", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.EmptyResult, cancelToken);

    /// <summary>Unstar the given repo</summary>
    /// <param name="owner">owner of the repo to unstar</param>
    /// <param name="repo">name of the repo to unstar</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    [ForgejoEndpoint("DELETE", "/user/starred/{owner}/{repo}", "Unstar the given repo")]
    public Task UnstarRepositoryAsync(string owner, string repo, CancellationToken cancelToken = default)
        => DeleteRequest($"user/starred/{owner}/{repo}", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.EmptyResult, cancelToken);

    /// <summary>The repos that the given user has starred</summary>
    /// <param name="username">username of user</param>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>RepositoryList</returns>
    [ForgejoEndpoint("GET", "/users/{username}/starred", "The repos that the given user has starred")]
    public Task<Repository[]> ListUserStarredAsync(string username, PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest($"users/{username}/starred".WithQuery().Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.RepositoryArray, cancelToken);

    /// <summary>Follow a remote activitypub account</summary>
    /// <param name="options"></param>
    /// <param name="cancelToken">キャンセルトークン</param>
    [ForgejoEndpoint("POST", "/user/activitypub/follow", "Follow a remote activitypub account")]
    public Task FollowActivityPubUser(APRemoteFollowOption options, CancellationToken cancelToken = default)
        => PostRequest("user/activitypub/follow", options, ApiDataSerializerContext.Default.APRemoteFollowOption, cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.EmptyResult, cancelToken);
    #endregion

    #region User
    /// <summary>Search for users</summary>
    /// <param name="q">keyword</param>
    /// <param name="uid">ID of the user to search for</param>
    /// <param name="sort">sort order of results</param>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>SearchResults of a successful search</returns>
    [ForgejoEndpoint("GET", "/users/search", "Search for users")]
    public Task<UserSearchResults> SearchAsync(string? q = default, long? uid = default, string? sort = default, PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest("users/search".WithQuery().Param(q).Param(uid).Param(sort).Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.UserSearchResults, cancelToken);

    /// <summary>Get a user</summary>
    /// <param name="username">username of user to get</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>User</returns>
    [ForgejoEndpoint("GET", "/users/{username}", "Get a user")]
    public Task<User> GetAsync(string username, CancellationToken cancelToken = default)
        => GetRequest($"users/{username}", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.User, cancelToken);
    #endregion

    #region Repository
    /// <summary>List the repos that the authenticated user owns</summary>
    /// <param name="order_by">order the repositories</param>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>RepositoryList</returns>
    [ForgejoEndpoint("GET", "/user/repos", "List the repos that the authenticated user owns")]
    public Task<Repository[]> ListRepositoriesAsync(string? order_by = default, PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest("user/repos".WithQuery().Param(order_by).Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.RepositoryArray, cancelToken);

    /// <summary>Create a repository</summary>
    /// <param name="options"></param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>Repository</returns>
    [ForgejoEndpoint("POST", "/user/repos", "Create a repository")]
    public Task<Repository> CreateRepositoryAsync(CreateRepoOption options, CancellationToken cancelToken = default)
        => PostRequest("user/repos", options, ApiDataSerializerContext.Default.CreateRepoOption, cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.Repository, cancelToken);

    /// <summary>List the repos owned by the given user</summary>
    /// <param name="username">username of user</param>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>RepositoryList</returns>
    [ForgejoEndpoint("GET", "/users/{username}/repos", "List the repos owned by the given user")]
    public Task<Repository[]> ListUserRepositoriesAsync(string username, PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest($"users/{username}/repos".WithQuery().Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.RepositoryArray, cancelToken);
    #endregion

    #region Subscription
    /// <summary>List repositories watched by the authenticated user</summary>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>RepositoryList</returns>
    [ForgejoEndpoint("GET", "/user/subscriptions", "List repositories watched by the authenticated user")]
    public Task<Repository[]> ListSubscriptionsAsync(PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest("user/subscriptions".WithQuery().Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.RepositoryArray, cancelToken);

    /// <summary>List the repositories watched by a user</summary>
    /// <param name="username">username of the user</param>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>RepositoryList</returns>
    [ForgejoEndpoint("GET", "/users/{username}/subscriptions", "List the repositories watched by a user")]
    public Task<Repository[]> ListUserSubscriptionsAsync(string username, PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest($"users/{username}/subscriptions".WithQuery().Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.RepositoryArray, cancelToken);
    #endregion

    #region Issue
    /// <summary>Get list of all existing stopwatches</summary>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>StopWatchList</returns>
    [ForgejoEndpoint("GET", "/user/stopwatches", "Get list of all existing stopwatches")]
    public Task<StopWatch[]> ListStopwatchesAsync(PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest("user/stopwatches".WithQuery().Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.StopWatchArray, cancelToken);

    /// <summary>List the current user&apos;s tracked times</summary>
    /// <param name="since">Only show times updated after the given time. This is a timestamp in RFC 3339 format</param>
    /// <param name="before">Only show times updated before the given time. This is a timestamp in RFC 3339 format</param>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>TrackedTimeList</returns>
    [ForgejoEndpoint("GET", "/user/times", "List the current user's tracked times")]
    public Task<TrackedTime[]> ListTimesAsync(DateTimeOffset? since = default, DateTimeOffset? before = default, PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest("user/times".WithQuery().Param(since).Param(before).Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.TrackedTimeArray, cancelToken);
    #endregion

    #region GpgKey
    /// <summary>Get a Token to verify</summary>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>APIString is a string response</returns>
    [ForgejoEndpoint("GET", "/user/gpg_key_token", "Get a Token to verify")]
    public Task<string> GetGpgKeyTokenAsync(CancellationToken cancelToken = default)
        => GetRequest("user/gpg_key_token", cancelToken).TextResponseAsync(cancelToken);

    /// <summary>Verify a GPG key</summary>
    /// <param name="options"></param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>GPGKey</returns>
    [ForgejoEndpoint("POST", "/user/gpg_key_verify", "Verify a GPG key")]
    public Task<GPGKey> VerifyGpgKeyTokenAsync(VerifyGPGKeyOption options, CancellationToken cancelToken = default)
        => PostRequest("user/gpg_key_verify", options, ApiDataSerializerContext.Default.VerifyGPGKeyOption, cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.GPGKey, cancelToken);

    /// <summary>List the authenticated user&apos;s GPG keys</summary>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>GPGKeyList</returns>
    [ForgejoEndpoint("GET", "/user/gpg_keys", "List the authenticated user's GPG keys")]
    public Task<GPGKey[]> ListGpgKeysAsync(PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest("user/gpg_keys".WithQuery().Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.GPGKeyArray, cancelToken);

    /// <summary>Get a GPG key</summary>
    /// <param name="id">id of key to get</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>GPGKey</returns>
    [ForgejoEndpoint("GET", "/user/gpg_keys/{id}", "Get a GPG key")]
    public Task<GPGKey> GetGpgKeyAsync(long id, CancellationToken cancelToken = default)
        => GetRequest($"user/gpg_keys/{id}", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.GPGKey, cancelToken);

    /// <summary>Add a GPG public key to current user&apos;s account</summary>
    /// <param name="options"></param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>GPGKey</returns>
    [ForgejoEndpoint("POST", "/user/gpg_keys", "Add a GPG public key to current user's account")]
    public Task<GPGKey> CreateGpgKeyAsync(CreateGPGKeyOption options, CancellationToken cancelToken = default)
        => PostRequest("user/gpg_keys", options, ApiDataSerializerContext.Default.CreateGPGKeyOption, cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.GPGKey, cancelToken);

    /// <summary>Remove a GPG public key from current user&apos;s account</summary>
    /// <param name="id">id of key to delete</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    [ForgejoEndpoint("DELETE", "/user/gpg_keys/{id}", "Remove a GPG public key from current user's account")]
    public Task DeleteGpgKeyAsync(long id, CancellationToken cancelToken = default)
        => DeleteRequest($"user/gpg_keys/{id}", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.EmptyResult, cancelToken);

    /// <summary>List the given user&apos;s GPG keys</summary>
    /// <param name="username">username of user</param>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>GPGKeyList</returns>
    [ForgejoEndpoint("GET", "/users/{username}/gpg_keys", "List the given user's GPG keys")]
    public Task<GPGKey[]> ListUserGpgKeysAsync(string username, PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest($"users/{username}/gpg_keys".WithQuery().Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.GPGKeyArray, cancelToken);
    #endregion

    #region PublicKey
    /// <summary>List the authenticated user&apos;s public keys</summary>
    /// <param name="fingerprint">fingerprint of the key</param>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>PublicKeyList</returns>
    [ForgejoEndpoint("GET", "/user/keys", "List the authenticated user's public keys")]
    public Task<PublicKey[]> ListPublicKeysAsync(string? fingerprint = default, PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest("user/keys".WithQuery().Param(fingerprint).Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.PublicKeyArray, cancelToken);

    /// <summary>List the authenticated user&apos;s public keys</summary>
    /// <param name="auth">BASIC認証情報</param>
    /// <param name="fingerprint">fingerprint of the key</param>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>PublicKeyList</returns>
    [ForgejoEndpoint("GET", "/user/keys", "List the authenticated user's public keys")]
    [ManualEdit("同種のAPIを同じように扱えるよう、Basic認証情報オーバロードを用意。")]
    public Task<PublicKey[]> ListPublicKeysAsync(BasicAuthCredential auth, string? fingerprint = default, PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest(auth, "user/keys".WithQuery().Param(fingerprint).Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.PublicKeyArray, cancelToken);

    /// <summary>Get a public key</summary>
    /// <param name="id">id of key to get</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>PublicKey</returns>
    [ForgejoEndpoint("GET", "/user/keys/{id}", "Get a public key")]
    public Task<PublicKey> GetPublicKeyAsync(long id, CancellationToken cancelToken = default)
        => GetRequest($"user/keys/{id}", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.PublicKey, cancelToken);

    /// <summary>Get a public key</summary>
    /// <param name="auth">BASIC認証情報</param>
    /// <param name="id">id of key to get</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>PublicKey</returns>
    [ForgejoEndpoint("GET", "/user/keys/{id}", "Get a public key")]
    [ManualEdit("同種のAPIを同じように扱えるよう、Basic認証情報オーバロードを用意。")]
    public Task<PublicKey> GetPublicKeyAsync(BasicAuthCredential auth, long id, CancellationToken cancelToken = default)
        => GetRequest(auth, $"user/keys/{id}", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.PublicKey, cancelToken);

    /// <summary>Create a public key</summary>
    /// <param name="auth">BASIC認証情報</param>
    /// <param name="options"></param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>PublicKey</returns>
    [ForgejoEndpoint("POST", "/user/keys", "Create a public key")]
    [ManualEdit("このAPIはトークン認証では通らない。Basic認証情報を利用。")]
    public Task<PublicKey> AddPublicKeyAsync(BasicAuthCredential auth, CreateKeyOption options, CancellationToken cancelToken = default)
        => PostRequest(auth, "user/keys", options, ApiDataSerializerContext.Default.CreateKeyOption, cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.PublicKey, cancelToken);

    /// <summary>Delete a public key</summary>
    /// <param name="id">id of key to delete</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    [ForgejoEndpoint("DELETE", "/user/keys/{id}", "Delete a public key")]
    public Task DeletePublicKeyAsync(long id, CancellationToken cancelToken = default)
        => DeleteRequest($"user/keys/{id}", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.EmptyResult, cancelToken);

    /// <summary>Delete a public key</summary>
    /// <param name="auth">BASIC認証情報</param>
    /// <param name="id">id of key to delete</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    [ForgejoEndpoint("DELETE", "/user/keys/{id}", "Delete a public key")]
    [ManualEdit("同種のAPIを同じように扱えるよう、Basic認証情報オーバロードを用意。")]
    public Task DeletePublicKeyAsync(BasicAuthCredential auth, long id, CancellationToken cancelToken = default)
        => DeleteRequest(auth, $"user/keys/{id}", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.EmptyResult, cancelToken);

    /// <summary>List the given user&apos;s public keys</summary>
    /// <param name="username">username of user</param>
    /// <param name="fingerprint">fingerprint of the key</param>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>PublicKeyList</returns>
    [ForgejoEndpoint("GET", "/users/{username}/keys", "List the given user's public keys")]
    public Task<PublicKey[]> ListUserPublicKeysAsync(string username, string? fingerprint = default, PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest($"users/{username}/keys".WithQuery().Param(fingerprint).Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.PublicKeyArray, cancelToken);
    #endregion

    #region Webhook
    /// <summary>List the authenticated user&apos;s webhooks</summary>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>HookListWithoutPagination - Hooks without pagination headers</returns>
    [ForgejoEndpoint("GET", "/user/hooks", "List the authenticated user's webhooks")]
    public Task<Hook[]> ListWebhooksAsync(PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest("user/hooks".WithQuery().Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.HookArray, cancelToken);

    /// <summary>Get a hook</summary>
    /// <param name="id">id of the hook to get</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>Hook</returns>
    [ForgejoEndpoint("GET", "/user/hooks/{id}", "Get a hook")]
    public Task<Hook> GetWebhookAsync(long id, CancellationToken cancelToken = default)
        => GetRequest($"user/hooks/{id}", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.Hook, cancelToken);

    /// <summary>Create a hook</summary>
    /// <param name="options"></param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>Hook</returns>
    [ForgejoEndpoint("POST", "/user/hooks", "Create a hook")]
    public Task<Hook> CreateWebhookAsync(CreateHookOption options, CancellationToken cancelToken = default)
        => PostRequest("user/hooks", options, ApiDataSerializerContext.Default.CreateHookOption, cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.Hook, cancelToken);

    /// <summary>Update a hook</summary>
    /// <param name="id">id of the hook to update</param>
    /// <param name="options"></param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>Hook</returns>
    [ForgejoEndpoint("PATCH", "/user/hooks/{id}", "Update a hook")]
    public Task<Hook> UpdateWebhookAsync(long id, EditHookOption options, CancellationToken cancelToken = default)
        => PatchRequest($"user/hooks/{id}", options, ApiDataSerializerContext.Default.EditHookOption, cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.Hook, cancelToken);

    /// <summary>Delete a hook</summary>
    /// <param name="id">id of the hook to delete</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    [ForgejoEndpoint("DELETE", "/user/hooks/{id}", "Delete a hook")]
    public Task DeleteWebhookAsync(long id, CancellationToken cancelToken = default)
        => DeleteRequest($"user/hooks/{id}", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.EmptyResult, cancelToken);
    #endregion

    #region Actions Runnners
    /// <summary>Get the user&apos;s runners</summary>
    /// <param name="visible">whether to include all visible runners (true) or only those that are directly owned by the user (false)</param>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>ActionRunnerList is a list of Forgejo Action runners</returns>
    [ForgejoEndpoint("GET", "/user/actions/runners", "Get the user's runners")]
    public Task<ActionRunner[]> ListActionsRunnersAsync(bool? visible = default, PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest("user/actions/runners".WithQuery().Param(visible).Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.ActionRunnerArray, cancelToken);

    /// <summary>Get a particular runner that belongs to the user</summary>
    /// <param name="runner_id">ID of the runner</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>ActionRunner represents a runner</returns>
    [ForgejoEndpoint("GET", "/user/actions/runners/{runner_id}", "Get a particular runner that belongs to the user")]
    [ManualEdit("runner_id の型を変更")]
    public Task<ActionRunner> GetActionsRunnerAsync(long runner_id, CancellationToken cancelToken = default)
        => GetRequest($"user/actions/runners/{runner_id}", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.ActionRunner, cancelToken);

    /// <summary>Register a new user-level runner</summary>
    /// <param name="options"></param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>RegisterRunnerResponse contains the details of the just registered runner.</returns>
    [ForgejoEndpoint("POST", "/user/actions/runners", "Register a new user-level runner")]
    public Task<RegisterRunnerResponse> CreateActionsRunnerAsync(RegisterRunnerOptions options, CancellationToken cancelToken = default)
        => PostRequest("user/actions/runners", options, ApiDataSerializerContext.Default.RegisterRunnerOptions, cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.RegisterRunnerResponse, cancelToken);

    /// <summary>Delete a particular user-level runner</summary>
    /// <param name="runner_id">ID of the runner</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    [ForgejoEndpoint("DELETE", "/user/actions/runners/{runner_id}", "Delete a particular user-level runner")]
    [ManualEdit("runner_id の型を変更")]
    public Task DeleteActionsRunnerAsync(long runner_id, CancellationToken cancelToken = default)
        => DeleteRequest($"user/actions/runners/{runner_id}", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.EmptyResult, cancelToken);
    #endregion

    #region Actions Tasks
    /// <summary>Search for user&apos;s action jobs according filter conditions</summary>
    /// <param name="labels">a comma separated list of run job labels to search for</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>RunJobList is a list of action run jobs</returns>
    [ForgejoEndpoint("GET", "/user/actions/runners/jobs", "Search for user's action jobs according filter conditions")]
    [ManualEdit("戻り値を nullable に変更")]
    public Task<ActionRunJob[]?> ListActionsJobsAsync(string? labels = default, CancellationToken cancelToken = default)
        => GetRequest("user/actions/runners/jobs".WithQuery().Param(labels), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.ActionRunJobArray, cancelToken);
    #endregion

    #region Actions Secrets
    /// <summary>List actions secrets of the current user</summary>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>SecretList</returns>
    [ForgejoEndpoint("GET", "/user/actions/secrets", "List actions secrets of the current user")]
    public Task<Secret[]> ListActionsSecretsAsync(PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest("user/actions/secrets".WithQuery().Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.SecretArray, cancelToken);

    /// <summary>Create or Update a secret value in a user scope</summary>
    /// <param name="secretname">name of the secret</param>
    /// <param name="options"></param>
    /// <param name="cancelToken">キャンセルトークン</param>
    [ForgejoEndpoint("PUT", "/user/actions/secrets/{secretname}", "Create or Update a secret value in a user scope")]
    public Task SetActionsSecretAsync(string secretname, CreateOrUpdateSecretOption options, CancellationToken cancelToken = default)
        => PutRequest($"user/actions/secrets/{secretname}", options, ApiDataSerializerContext.Default.CreateOrUpdateSecretOption, cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.EmptyResult, cancelToken);

    /// <summary>Delete a secret in a user scope</summary>
    /// <param name="secretname">name of the secret</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    [ForgejoEndpoint("DELETE", "/user/actions/secrets/{secretname}", "Delete a secret in a user scope")]
    public Task DeleteActionsSecretAsync(string secretname, CancellationToken cancelToken = default)
        => DeleteRequest($"user/actions/secrets/{secretname}", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.EmptyResult, cancelToken);
    #endregion

    #region Actions Variables
    /// <summary>Get the user-level list of variables which is created by current doer</summary>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>VariableList</returns>
    [ForgejoEndpoint("GET", "/user/actions/variables", "Get the user-level list of variables which is created by current doer")]
    public Task<ActionVariable[]> ListActionsVariablesAsync(PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest("user/actions/variables".WithQuery().Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.ActionVariableArray, cancelToken);

    /// <summary>Get a user-level variable which is created by current doer</summary>
    /// <param name="variablename">name of the variable</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>ActionVariable</returns>
    [ForgejoEndpoint("GET", "/user/actions/variables/{variablename}", "Get a user-level variable which is created by current doer")]
    public Task<ActionVariable> GetActionsVariableAsync(string variablename, CancellationToken cancelToken = default)
        => GetRequest($"user/actions/variables/{variablename}", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.ActionVariable, cancelToken);

    /// <summary>Create a user-level variable</summary>
    /// <param name="variablename">name of the variable</param>
    /// <param name="options"></param>
    /// <param name="cancelToken">キャンセルトークン</param>
    [ForgejoEndpoint("POST", "/user/actions/variables/{variablename}", "Create a user-level variable")]
    public Task CreateActionsVariableAsync(string variablename, CreateVariableOption options, CancellationToken cancelToken = default)
        => PostRequest($"user/actions/variables/{variablename}", options, ApiDataSerializerContext.Default.CreateVariableOption, cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.EmptyResult, cancelToken);

    /// <summary>Update a user-level variable which is created by current doer</summary>
    /// <param name="variablename">name of the variable</param>
    /// <param name="options"></param>
    /// <param name="cancelToken">キャンセルトークン</param>
    [ForgejoEndpoint("PUT", "/user/actions/variables/{variablename}", "Update a user-level variable which is created by current doer")]
    public Task UpdateActionsVariableAsync(string variablename, UpdateVariableOption options, CancellationToken cancelToken = default)
        => PutRequest($"user/actions/variables/{variablename}", options, ApiDataSerializerContext.Default.UpdateVariableOption, cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.EmptyResult, cancelToken);

    /// <summary>Delete a user-level variable which is created by current doer</summary>
    /// <param name="variablename">name of the variable</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    [ForgejoEndpoint("DELETE", "/user/actions/variables/{variablename}", "Delete a user-level variable which is created by current doer")]
    public Task DeleteActionsVariableAsync(string variablename, CancellationToken cancelToken = default)
        => DeleteRequest($"user/actions/variables/{variablename}", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.EmptyResult, cancelToken);
    #endregion

    #region Application
    /// <summary>List the authenticated user&apos;s oauth2 applications</summary>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>OAuth2ApplicationList represents a list of OAuth2 applications.</returns>
    [ForgejoEndpoint("GET", "/user/applications/oauth2", "List the authenticated user's oauth2 applications")]
    public Task<OAuth2Application[]> ListOAuth2ApplicationsAsync(PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest("user/applications/oauth2".WithQuery().Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.OAuth2ApplicationArray, cancelToken);

    /// <summary>Creates a new OAuth2 application</summary>
    /// <param name="options"></param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>OAuth2Application</returns>
    [ForgejoEndpoint("POST", "/user/applications/oauth2", "Creates a new OAuth2 application")]
    [ManualEdit("戻り値を OAuth2Application に変更")]
    public Task<OAuth2Application> CreateOAuth2ApplicationAsync(CreateOAuth2ApplicationOptions options, CancellationToken cancelToken = default)
        => PostRequest("user/applications/oauth2", options, ApiDataSerializerContext.Default.CreateOAuth2ApplicationOptions, cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.OAuth2Application, cancelToken);

    /// <summary>Get an OAuth2 application</summary>
    /// <param name="id">Application ID to be found</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>OAuth2Application</returns>
    [ForgejoEndpoint("GET", "/user/applications/oauth2/{id}", "Get an OAuth2 application")]
    [ManualEdit("戻り値を OAuth2Application に変更")]
    public Task<OAuth2Application> GetOAuth2ApplicationAsync(long id, CancellationToken cancelToken = default)
        => GetRequest($"user/applications/oauth2/{id}", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.OAuth2Application, cancelToken);

    /// <summary>Update an OAuth2 application, this includes regenerating the client secret</summary>
    /// <param name="id">application to be updated</param>
    /// <param name="options"></param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>OAuth2Application</returns>
    [ForgejoEndpoint("PATCH", "/user/applications/oauth2/{id}", "Update an OAuth2 application, this includes regenerating the client secret")]
    [ManualEdit("戻り値を OAuth2Application に変更")]
    public Task<OAuth2Application> UpdateOAuth2ApplicationAsync(long id, CreateOAuth2ApplicationOptions options, CancellationToken cancelToken = default)
        => PatchRequest($"user/applications/oauth2/{id}", options, ApiDataSerializerContext.Default.CreateOAuth2ApplicationOptions, cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.OAuth2Application, cancelToken);

    /// <summary>Delete an OAuth2 application</summary>
    /// <param name="id">token to be deleted</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    [ForgejoEndpoint("DELETE", "/user/applications/oauth2/{id}", "Delete an OAuth2 application")]
    public Task DeleteOAuth2ApplicationAsync(long id, CancellationToken cancelToken = default)
        => DeleteRequest($"user/applications/oauth2/{id}", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.EmptyResult, cancelToken);
    #endregion

    #region Token
    /// <summary>List the specified user&apos;s access tokens</summary>
    /// <param name="username">username of user</param>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>AccessTokenList</returns>
    [ForgejoEndpoint("GET", "/users/{username}/tokens", "List the specified user's access tokens")]
    public Task<AccessToken[]> ListUserApiTokensAsync(string username, PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest($"users/{username}/tokens".WithQuery().Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.AccessTokenArray, cancelToken);

    /// <summary>List the specified user&apos;s access tokens</summary>
    /// <param name="auth">BASIC認証情報</param>
    /// <param name="username">username of user</param>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>AccessTokenList</returns>
    [ForgejoEndpoint("GET", "/users/{username}/tokens", "List the specified user's access tokens")]
    [ManualEdit("同種のAPIを同じように扱えるよう、Basic認証情報オーバロードを用意。")]
    public Task<AccessToken[]> ListUserApiTokensAsync(BasicAuthCredential auth, string username, PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest(auth, $"users/{username}/tokens".WithQuery().Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.AccessTokenArray, cancelToken);

    /// <summary>Generate an access token for the specified user</summary>
    /// <param name="auth">BASIC認証情報</param>
    /// <param name="username">username of user</param>
    /// <param name="options"></param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>AccessToken represents an API access token.</returns>
    [ForgejoEndpoint("POST", "/users/{username}/tokens", "Generate an access token for the specified user")]
    [ManualEdit("このAPIはトークン認証では通らない。Basic認証情報を利用。")]
    public Task<AccessToken> CreateUserApiTokenAsync(BasicAuthCredential auth, string username, CreateAccessTokenOption options, CancellationToken cancelToken = default)
        => PostRequest(auth, $"users/{username}/tokens", options, ApiDataSerializerContext.Default.CreateAccessTokenOption, cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.AccessToken, cancelToken);

    /// <summary>Delete an access token from the specified user&apos;s account</summary>
    /// <param name="auth">BASIC認証情報</param>
    /// <param name="username">username of user</param>
    /// <param name="token">token to be deleted, identified by ID and if not available by name</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    [ForgejoEndpoint("DELETE", "/users/{username}/tokens/{token}", "Delete an access token from the specified user's account")]
    [ManualEdit("このAPIはトークン認証では通らない。Basic認証情報を利用。")]
    public Task DeleteUserApiTokenAsync(BasicAuthCredential auth, string username, string token, CancellationToken cancelToken = default)
        => DeleteRequest(auth, $"users/{username}/tokens/{token}", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.EmptyResult, cancelToken);
    #endregion

    #region Quota
    /// <summary>List the artifacts affecting the authenticated user&apos;s quota</summary>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>QuotaUsedArtifactList</returns>
    [ForgejoEndpoint("GET", "/user/quota/artifacts", "List the artifacts affecting the authenticated user's quota")]
    public Task<QuotaUsedArtifact[]> ListQuotaArtifactsAsync(PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest("user/quota/artifacts".WithQuery().Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.QuotaUsedArtifactArray, cancelToken);

    /// <summary>List the attachments affecting the authenticated user&apos;s quota</summary>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>QuotaUsedAttachmentList</returns>
    [ForgejoEndpoint("GET", "/user/quota/attachments", "List the attachments affecting the authenticated user's quota")]
    public Task<QuotaUsedAttachment[]> ListQuotaAttachmentsAsync(PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest("user/quota/attachments".WithQuery().Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.QuotaUsedAttachmentArray, cancelToken);

    /// <summary>List the packages affecting the authenticated user&apos;s quota</summary>
    /// <param name="paging">ページングオプション</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>QuotaUsedPackageList</returns>
    [ForgejoEndpoint("GET", "/user/quota/packages", "List the packages affecting the authenticated user's quota")]
    public Task<QuotaUsedPackage[]> ListQuotaPackagesAsync(PagingOptions paging = default, CancellationToken cancelToken = default)
        => GetRequest("user/quota/packages".WithQuery().Param(paging), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.QuotaUsedPackageArray, cancelToken);

    /// <summary>Get quota information for the authenticated user</summary>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>QuotaInfo</returns>
    [ForgejoEndpoint("GET", "/user/quota", "Get quota information for the authenticated user")]
    public Task<QuotaInfo> GetQuotaAsync(CancellationToken cancelToken = default)
        => GetRequest("user/quota", cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.QuotaInfo, cancelToken);

    /// <summary>Check if the authenticated user is over quota for a given subject</summary>
    /// <param name="subject">subject of the quota</param>
    /// <param name="cancelToken">キャンセルトークン</param>
    /// <returns>Returns true if the action is accepted.</returns>
    [ForgejoEndpoint("GET", "/user/quota/check", "Check if the authenticated user is over quota for a given subject")]
    public Task<bool> CheckQuotaOverAsync(string subject, CancellationToken cancelToken = default)
        => GetRequest("user/quota/check".WithQuery().Param(subject), cancelToken).JsonResponseAsync(ApiDataSerializerContext.Default.Boolean, cancelToken);
    #endregion

}
