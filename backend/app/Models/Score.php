<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;

class Score extends Model
{
    use HasFactory;

    protected $fillable = [
        'user_id',
        'session_id',
        'final_score',
        'has_passed',
        'has_failed',
        'pass_mark',
    ];

    protected $casts = [
        'final_score' => 'integer',
        'has_passed' => 'boolean',
        'has_failed' => 'boolean',
        'pass_mark' => 'integer',
    ];

    /**
     * Get the user for the score.
     */
    public function user()
    {
        return $this->belongsTo(User::class);
    }

    /**
     * Get the session for the score.
     */
    public function session()
    {
        return $this->belongsTo(DrivingSession::class);
    }
}
