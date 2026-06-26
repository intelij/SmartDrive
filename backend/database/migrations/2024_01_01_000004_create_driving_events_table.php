<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    /**
     * Run the migrations.
     */
    public function up(): void
    {
        Schema::create('driving_events', function (Blueprint $table) {
            $table->id();
            $table->foreignId('session_id')->constrained('driving_sessions')->onDelete('cascade');
            $table->string('event_type');
            $table->text('description');
            $table->decimal('location_x', 10, 2)->nullable();
            $table->decimal('location_y', 10, 2)->nullable();
            $table->decimal('location_z', 10, 2)->nullable();
            $table->integer('score_change')->default(0);
            $table->decimal('speed', 8, 2)->nullable();
            $table->string('road_sign_type')->nullable();
            $table->json('additional_data')->nullable();
            $table->float('timestamp')->nullable();
            $table->timestamps();
        });
    }

    /**
     * Reverse the migrations.
     */
    public function down(): void
    {
        Schema::dropIfExists('driving_events');
    }
};
