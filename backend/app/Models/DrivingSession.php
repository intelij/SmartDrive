<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;

class DrivingSession extends Model
{
    use HasFactory;

    protected $fillable = [
        'user_id',
        'lesson_id',
        'mode', // 'practice', 'test', 'lesson'
        'started_at',
        'ended_at',
        'duration',
        'is_completed',
        'weather',
    ];

    protected $casts = [
        'started_at' => 'datetime',
        'ended_at' => 'datetime',
        'duration' => 'float',
        'is_completed' => 'boolean',
    ];

    /**
     * Get the user that owns the session.
     */
    public function user()
    {
        return $this->belongsTo(User::class);
    }

    /**
     * Get the lesson for the session.
     */
    public function lesson()
    {
        return $this->belongsTo(Lesson::class);
    }

    /**
     * Get the driving events for the session.
     */
    public function drivingEvents()
    {
        return $this->hasMany(DrivingEvent::class);
    }

    /**
     * Get the score for the session.
     */
    public function score()
    {
        return $this->hasOne(Score::class);
    }

    /**
     * Get the report for the session.
     */
    public function report()
    {
        return $this->hasOne(Report::class);
    }
}
