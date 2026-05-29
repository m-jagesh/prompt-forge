using Prometheus;

namespace PromptVault.Api.Infrastructure.Metrics;

public interface IMetricsRegistry
{
    Counter VerificationCounter { get; }
    Counter LoginCounter { get; }
    Counter RefreshCounter { get; }
    Counter ClaimCounter { get; }
    Counter PasswordResetCounter { get; }
    Counter AuditCaptureCounter { get; }
    Counter PromptEditCounter { get; }
    Counter PromptDeleteCounter { get; }
    Counter PromptOwnershipClaimsCounter { get; }
    Counter PromptsClaimedCounter { get; }
    Counter VoteOperationsCounter { get; }
    Counter CopyOperationsCounter { get; }
    Counter VersionOperationsCounter { get; }
    Histogram BookmarkLatency { get; }
    Histogram RegistrationLatency { get; }
    Histogram PromptViewLatency { get; }
    Histogram AdoptionTime { get; }
    Histogram PromptEditLatency { get; }
    Histogram PromptDeleteLatency { get; }
    Histogram PromptOwnershipClaimDuration { get; }
    Histogram VoteLatency { get; }
    Histogram CopyLatency { get; }
    Histogram VersionRestoreDuration { get; }
    Histogram VersionHistoryLoadDuration { get; }
    Gauge ActiveVersionsPerPrompt { get; }
    Counter EmailOperationsCounter { get; }
    Gauge EmailQueueDepth { get; }
    Histogram EmailProcessingDuration { get; }

    void IncrementVerificationCounter(string result);
    void IncrementLoginCounter(string result);
    void IncrementRefreshCounter(string result);
    void IncrementClaimCounter();
    void IncrementPasswordResetCounter(string result);
    void IncrementAuditCaptureCounter(string result);
    void IncrementPromptEditCounter(string result);
    void IncrementPromptDeleteCounter(string result);
    void IncrementPromptOwnershipClaimsCounter(string result);
    void IncrementPromptsClaimedCounter(int count);
    void RecordRegistrationLatency(double seconds);
    void RecordPromptViewLatency(double seconds);
    void RecordAdoptionTime(double seconds);
    void RecordPromptEditLatency(double seconds);
    void RecordPromptDeleteLatency(double seconds);
    void RecordPromptOwnershipClaimDuration(double seconds);
    void IncrementVoteOperations(string action, string status);
    void RecordVoteLatency(double milliseconds);
    void IncrementCopyOperations(string status);
    void RecordCopyLatency(double milliseconds);
    void IncrementVersionOperations(string action);
    void RecordVersionRestoreDuration(double seconds);
    void RecordVersionHistoryLoadDuration(double seconds);
    void SetActiveVersionsPerPrompt(string promptId, int count);
    void IncrementEmailOperations(string type, string status);
    void SetEmailQueueDepth(string priority, int count);
    void RecordEmailProcessingDuration(double seconds);
}

public class MetricsRegistry : IMetricsRegistry
{
    public Counter VerificationCounter { get; }
    public Counter LoginCounter { get; }
    public Counter RefreshCounter { get; }
    public Counter ClaimCounter { get; }
    public Counter PasswordResetCounter { get; }
    public Counter AuditCaptureCounter { get; }
    public Counter PromptEditCounter { get; }
    public Counter PromptDeleteCounter { get; }
    public Counter PromptOwnershipClaimsCounter { get; }
    public Counter PromptsClaimedCounter { get; }
    public Counter VoteOperationsCounter { get; }
    public Histogram BookmarkLatency { get; }
    public Histogram RegistrationLatency { get; }
    public Histogram PromptViewLatency { get; }
    public Histogram AdoptionTime { get; }
    public Histogram PromptEditLatency { get; }
    public Histogram PromptDeleteLatency { get; }
    public Histogram PromptOwnershipClaimDuration { get; }
    public Histogram VoteLatency { get; }
    public Counter CopyOperationsCounter { get; }
    public Histogram CopyLatency { get; }
    public Counter VersionOperationsCounter { get; }
    public Histogram VersionRestoreDuration { get; }
    public Histogram VersionHistoryLoadDuration { get; }
    public Gauge ActiveVersionsPerPrompt { get; }
    public Counter EmailOperationsCounter { get; }
    public Gauge EmailQueueDepth { get; }
    public Histogram EmailProcessingDuration { get; }

    public MetricsRegistry()
    {
        VerificationCounter = Prometheus.Metrics.CreateCounter(
            "pv_verification_total",
            "Total verification attempts",
            new CounterConfiguration { LabelNames = new[] { "result" } }
        );

        LoginCounter = Prometheus.Metrics.CreateCounter(
            "pv_login_total",
            "Total login attempts",
            new CounterConfiguration { LabelNames = new[] { "result" } }
        );

        RefreshCounter = Prometheus.Metrics.CreateCounter(
            "pv_refresh_total",
            "Total token refresh attempts",
            new CounterConfiguration { LabelNames = new[] { "result" } }
        );

        ClaimCounter = Prometheus.Metrics.CreateCounter(
            "pv_claim_total",
            "Total legacy session claims"
        );

        PasswordResetCounter = Prometheus.Metrics.CreateCounter(
            "pv_password_reset_total",
            "Total password reset attempts",
            new CounterConfiguration { LabelNames = new[] { "result" } }
        );

        AuditCaptureCounter = Prometheus.Metrics.CreateCounter(
            "pv_audit_capture_total",
            "Total audit event capture attempts",
            new CounterConfiguration { LabelNames = new[] { "result" } }
        );

        PromptEditCounter = Prometheus.Metrics.CreateCounter(
            "pv_prompt_edit_total",
            "Total prompt edit attempts",
            new CounterConfiguration { LabelNames = new[] { "result" } }
        );

        PromptDeleteCounter = Prometheus.Metrics.CreateCounter(
            "pv_prompt_delete_total",
            "Total prompt delete attempts",
            new CounterConfiguration { LabelNames = new[] { "result" } }
        );

        BookmarkLatency = Prometheus.Metrics.CreateHistogram(
            "pv_bookmark_latency_seconds",
            "Bookmark operation latency in seconds",
            new HistogramConfiguration
            {
                LabelNames = new[] { "operation" },
                Buckets = Histogram.ExponentialBuckets(0.001, 2, 10), // 1ms to ~1s
            }
        );

        RegistrationLatency = Prometheus.Metrics.CreateHistogram(
            "pv_registration_latency_seconds",
            "User registration operation latency in seconds",
            new HistogramConfiguration
            {
                Buckets = Histogram.ExponentialBuckets(0.01, 2, 10), // 10ms to ~10s
            }
        );

        PromptViewLatency = Prometheus.Metrics.CreateHistogram(
            "pv_prompt_view_latency_seconds",
            "Prompt detail view operation latency in seconds",
            new HistogramConfiguration
            {
                Buckets = Histogram.ExponentialBuckets(0.001, 2, 10), // 1ms to ~1s
            }
        );

        AdoptionTime = Prometheus.Metrics.CreateHistogram(
            "pv_adoption_time_seconds",
            "Time from registration to first successful login (adoption metric)",
            new HistogramConfiguration
            {
                Buckets = Histogram.ExponentialBuckets(1, 2, 20), // 1s to ~12 days
            }
        );

        // T098: Add latency histograms for edit/delete operations
        PromptEditLatency = Prometheus.Metrics.CreateHistogram(
            "pv_prompt_edit_latency_seconds",
            "Prompt edit operation latency in seconds",
            new HistogramConfiguration
            {
                Buckets = Histogram.ExponentialBuckets(0.01, 2, 10), // 10ms to ~10s
            }
        );

        PromptDeleteLatency = Prometheus.Metrics.CreateHistogram(
            "pv_prompt_delete_latency_seconds",
            "Prompt delete operation latency in seconds",
            new HistogramConfiguration
            {
                Buckets = Histogram.ExponentialBuckets(0.01, 2, 10), // 10ms to ~10s
            }
        );

        // Prompt ownership claim metrics
        PromptOwnershipClaimsCounter = Prometheus.Metrics.CreateCounter(
            "pv_prompt_ownership_claims_total",
            "Total number of claim ownership operations",
            new CounterConfiguration
            {
                LabelNames = new[] { "result" }, // success, partial, failure
            }
        );

        PromptsClaimedCounter = Prometheus.Metrics.CreateCounter(
            "pv_prompts_claimed_total",
            "Total number of individual prompts claimed"
        );

        PromptOwnershipClaimDuration = Prometheus.Metrics.CreateHistogram(
            "pv_prompt_ownership_claim_duration_seconds",
            "Claim ownership operation duration in seconds",
            new HistogramConfiguration
            {
                Buckets = Histogram.ExponentialBuckets(0.01, 2, 10), // 10ms to ~10s
            }
        );

        // Vote metrics
        VoteOperationsCounter = Prometheus.Metrics.CreateCounter(
            "pv_vote_operations_total",
            "Total number of vote operations",
            new CounterConfiguration
            {
                LabelNames = new[] { "action", "status" }, // action: created/removed/changed, status: success/failure
            }
        );

        VoteLatency = Prometheus.Metrics.CreateHistogram(
            "pv_vote_latency_milliseconds",
            "Vote operation latency in milliseconds",
            new HistogramConfiguration
            {
                Buckets = Histogram.ExponentialBuckets(1, 2, 10), // 1ms to ~1s
            }
        );

        CopyOperationsCounter = Prometheus.Metrics.CreateCounter(
            "pv_copy_operations_total",
            "Total number of copy operations",
            new CounterConfiguration
            {
                LabelNames = new[] { "status" }, // success, failure, rate_limited
            }
        );

        CopyLatency = Prometheus.Metrics.CreateHistogram(
            "pv_copy_latency_milliseconds",
            "Copy operation latency in milliseconds",
            new HistogramConfiguration
            {
                Buckets = Histogram.ExponentialBuckets(1, 2, 10), // 1ms to ~1s
            }
        );

        // Version metrics (Phase 7)
        VersionOperationsCounter = Prometheus.Metrics.CreateCounter(
            "pv_version_operations_total",
            "Total number of version operations",
            new CounterConfiguration
            {
                LabelNames = new[] { "action" }, // created, viewed, restored
            }
        );

        VersionRestoreDuration = Prometheus.Metrics.CreateHistogram(
            "pv_version_restore_duration_seconds",
            "Version restore operation duration in seconds",
            new HistogramConfiguration
            {
                Buckets = Histogram.ExponentialBuckets(0.01, 2, 10), // 10ms to ~10s
            }
        );

        VersionHistoryLoadDuration = Prometheus.Metrics.CreateHistogram(
            "pv_version_history_load_duration_seconds",
            "Version history load operation duration in seconds",
            new HistogramConfiguration
            {
                Buckets = Histogram.ExponentialBuckets(0.001, 2, 10), // 1ms to ~1s
            }
        );

        ActiveVersionsPerPrompt = Prometheus.Metrics.CreateGauge(
            "pv_active_versions_per_prompt",
            "Number of active (non-archived) versions per prompt",
            new GaugeConfiguration { LabelNames = new[] { "prompt_id" } }
        );

        // Email metrics (Feature 023)
        EmailOperationsCounter = Prometheus.Metrics.CreateCounter(
            "pv_email_operations_total",
            "Total number of email operations",
            new CounterConfiguration
            {
                LabelNames = new[] { "type", "status" }, // type: queued/sent/failed, status: success/failure/retrying
            }
        );

        EmailQueueDepth = Prometheus.Metrics.CreateGauge(
            "pv_email_queue_depth",
            "Current number of emails pending in the queue",
            new GaugeConfiguration { LabelNames = new[] { "priority" } } // low, normal, high, critical
        );

        EmailProcessingDuration = Prometheus.Metrics.CreateHistogram(
            "pv_email_processing_duration_seconds",
            "Email processing duration in seconds (from queue to sent)",
            new HistogramConfiguration
            {
                Buckets = Histogram.ExponentialBuckets(0.1, 2, 10), // 100ms to ~100s
            }
        );
    }

    public void IncrementVerificationCounter(string result)
    {
        VerificationCounter.WithLabels(result).Inc();
    }

    public void IncrementLoginCounter(string result)
    {
        LoginCounter.WithLabels(result).Inc();
    }

    public void IncrementRefreshCounter(string result)
    {
        RefreshCounter.WithLabels(result).Inc();
    }

    public void IncrementClaimCounter()
    {
        ClaimCounter.Inc();
    }

    public void IncrementPasswordResetCounter(string result)
    {
        PasswordResetCounter.WithLabels(result).Inc();
    }

    public void IncrementAuditCaptureCounter(string result)
    {
        AuditCaptureCounter.WithLabels(result).Inc();
    }

    public void IncrementPromptEditCounter(string result)
    {
        PromptEditCounter.WithLabels(result).Inc();
    }

    public void IncrementPromptDeleteCounter(string result)
    {
        PromptDeleteCounter.WithLabels(result).Inc();
    }

    public void RecordRegistrationLatency(double seconds)
    {
        RegistrationLatency.Observe(seconds);
    }

    public void RecordPromptViewLatency(double seconds)
    {
        PromptViewLatency.Observe(seconds);
    }

    public void RecordAdoptionTime(double seconds)
    {
        AdoptionTime.Observe(seconds);
    }

    public void RecordPromptEditLatency(double seconds)
    {
        PromptEditLatency.Observe(seconds);
    }

    public void RecordPromptDeleteLatency(double seconds)
    {
        PromptDeleteLatency.Observe(seconds);
    }

    public void IncrementPromptOwnershipClaimsCounter(string result)
    {
        PromptOwnershipClaimsCounter.WithLabels(result).Inc();
    }

    public void IncrementPromptsClaimedCounter(int count)
    {
        PromptsClaimedCounter.Inc(count);
    }

    public void RecordPromptOwnershipClaimDuration(double seconds)
    {
        PromptOwnershipClaimDuration.Observe(seconds);
    }

    public void IncrementVoteOperations(string action, string status)
    {
        VoteOperationsCounter.WithLabels(action, status).Inc();
    }

    public void RecordVoteLatency(double milliseconds)
    {
        VoteLatency.Observe(milliseconds);
    }

    public void IncrementCopyOperations(string status)
    {
        CopyOperationsCounter.WithLabels(status).Inc();
    }

    public void RecordCopyLatency(double milliseconds)
    {
        CopyLatency.Observe(milliseconds);
    }

    public void IncrementVersionOperations(string action)
    {
        VersionOperationsCounter.WithLabels(action).Inc();
    }

    public void RecordVersionRestoreDuration(double seconds)
    {
        VersionRestoreDuration.Observe(seconds);
    }

    public void RecordVersionHistoryLoadDuration(double seconds)
    {
        VersionHistoryLoadDuration.Observe(seconds);
    }

    public void SetActiveVersionsPerPrompt(string promptId, int count)
    {
        ActiveVersionsPerPrompt.WithLabels(promptId).Set(count);
    }

    public void IncrementEmailOperations(string type, string status)
    {
        EmailOperationsCounter.WithLabels(type, status).Inc();
    }

    public void SetEmailQueueDepth(string priority, int count)
    {
        EmailQueueDepth.WithLabels(priority).Set(count);
    }

    public void RecordEmailProcessingDuration(double seconds)
    {
        EmailProcessingDuration.Observe(seconds);
    }
}
