<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;

class DrivingEvent extends Model
{
    use HasFactory;

    protected $fillable = [
        'session_id',
        'event_type',
        'description',
        'location_x',
        'location_y',
        'location_z',
        'score_change',
        'speed',
        'road_sign_type',
        'additional_data',
        'timestamp',
    ];

    protected $casts = [
        'location_x' => 'float',
        'location_y' => 'float',
        'location_z' => 'float',
        'score_change' => 'integer',
        'speed' => 'float',
        'additional_data' => 'array',
        'timestamp' => 'float',
    ];

    /**
     * Get the session for the event.
     */
    public function session()
    {
        return $this->belongsTo(DrivingSession::class);
    }
}
