namespace FantasyInformator.Shared.Extensions;

/// <summary>
/// Extension methods on <see cref="Type"/>.
/// </summary>
public static class TypeExtensions
{
    extension(Type type)
    {
        /// <summary>
        /// Creates the caller name of a method of the type: the full name of the type, a dot and the method name.
        /// </summary>
        /// <param name="methodName">The name of the method, such as <c>GetPlayersAsync</c>.</param>
        public string CreateCallerName(string methodName) => $"{type.FullName}.{methodName}";
    }
}
