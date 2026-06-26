<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;

class Lesson extends Model
{
    use HasFactory;

    protected $fillable = [
        'title',
        'description',
        'objectives',
        'pass_score',
        'time_limit',
        'unlock_order',
        'is_active',
    ];

    protected $casts = [
        'objectives' => 'array',
        'pass_score' => 'integer',
        'time_limit' => 'integer',
        'unlock_order' => 'integer',
        'is_active' => 'boolean',
    ];

    /**
     * Get the driving sessions for this lesson.
     */
    public function drivingSessions()
    {
        return $this->hasMany(DrivingSession::class);
    }
}
