<?php

use Illuminate\Http\Request;
use Illuminate\Support\Facades\Route;
use App\Http\Controllers\Auth\AuthController;
use App\Http\Controllers\LessonController;
use App\Http\Controllers\SessionController;
use App\Http\Controllers\ScoreController;
use App\Http\Controllers\ReportController;
use App\Http\Controllers\AIController;
use App\Http\Controllers\UserController;

/*
|--------------------------------------------------------------------------
| API Routes
|--------------------------------------------------------------------------
|
| Here is where you can register API routes for your application. These
| routes are loaded by the RouteServiceProvider and all of them will
| be assigned to the "api" middleware group. Make something great!
|
*/

// Public routes
Route::post('/register', [AuthController::class, 'register']);
Route::post('/login', [AuthController::class, 'login']);
Route::post('/forgot-password', [AuthController::class, 'forgotPassword']);

// Protected routes
Route::middleware('auth:sanctum')->group(function () {
    // Auth
    Route::post('/logout', [AuthController::class, 'logout']);
    Route::get('/profile', [UserController::class, 'profile']);
    Route::put('/profile', [UserController::class, 'updateProfile']);
    
    // Lessons
    Route::get('/lessons', [LessonController::class, 'index']);
    Route::get('/lessons/{id}', [LessonController::class, 'show']);
    
    // Sessions
    Route::post('/session/start', [SessionController::class, 'start']);
    Route::post('/session/end', [SessionController::class, 'end']);
    Route::get('/session/{id}', [SessionController::class, 'show']);
    Route::get('/sessions', [SessionController::class, 'index']);
    
    // Scoring
    Route::post('/score', [ScoreController::class, 'store']);
    Route::get('/score/{sessionId}', [ScoreController::class, 'show']);
    
    // Reports
    Route::get('/report/{id}', [ReportController::class, 'show']);
    Route::get('/reports', [ReportController::class, 'index']);
    
    // AI Feedback
    Route::post('/ai/explain', [AIController::class, 'explain']);
    Route::post('/ai/feedback', [AIController::class, 'feedback']);
    
    // Statistics
    Route::get('/statistics', [UserController::class, 'statistics']);
});
