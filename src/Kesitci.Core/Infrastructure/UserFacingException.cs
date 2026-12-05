namespace Kesitci.Core.Infrastructure;

/// <summary>Mesajı doğrudan kullanıcıya gösterilebilecek (Türkçe, anlaşılır) hata.</summary>
public sealed class UserFacingException(string message, Exception? inner = null) : Exception(message, inner);

/// <summary>Uzun işlemlerin arayüze bildirdiği ilerleme. Percent null ise belirsiz ilerleme.</summary>
public readonly record struct TaskProgress(double? Percent, string Text);
