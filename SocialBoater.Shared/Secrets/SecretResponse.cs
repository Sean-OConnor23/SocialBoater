using System;
using System.Collections.Generic;
using System.Text;

namespace SocialBoater.Shared.Secrets
{
    public class SecretResponse
    {
        public string SecretValue { get; set; } = string.Empty;
        public DateTime RetrievedAt { get; set; }
    }
}
