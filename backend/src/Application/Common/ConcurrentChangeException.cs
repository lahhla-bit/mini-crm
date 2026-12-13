namespace MiniCrm.Application.Common;

public sealed class ConcurrentChangeException(Exception inner) : Exception("The record was changed by another user.", inner);
