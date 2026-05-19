using System;
using System.Collections.Generic;

class AuditLog
{
    public int AuditId { get; set; }
    public int UserId { get; set; }
    public string Action { get; set; }
    public string TableName { get; set; }
    public int RecordId { get; set; }
    public string OldValues { get; set; }
    public string NewValues { get; set; }
    public DateTime Timestamp { get; set; }

    // Navigation Properties
    public User User { get; set; }
}
