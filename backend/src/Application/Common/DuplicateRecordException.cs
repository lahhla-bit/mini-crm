namespace MiniCrm.Application.Common;

public sealed class DuplicateRecordException(Exception inner) : Exception("A record with the same data already exists.", inner);
