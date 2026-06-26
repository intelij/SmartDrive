<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;

class Report extends Model
{
    use HasFactory;

    protected $fillable = [
        'user_id',
        'session_id',
        'final_score',
        'has_passed',
        'has_failed',
        'events_summary',
        'recommendations',
        'ai_feedback',
        'generated_at',
    ];

    protected $casts = [
        'final_score' => 'integer',
        'has_passed' => 'boolean',
        'has_failed' => 'boolean',
        'events_summary' => 'array',
        'recommendations' => 'array',
        'ai_feedback' => 'string',
        'generated_at' => 'datetime',
    ];

    /**
     * Get the user for the report.
     */
    public function user()
    {
        return $this->belongsTo(User::class);
    }

    /**
     * Get the session for the report.
     */
    public function session()
    {
        return $this->belongsTo(DrivingSession::class);
    }
}
