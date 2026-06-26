# DriveSmart - AI Driving Simulator

An educational driving simulator designed to teach learners how to drive safely before entering a real vehicle. Unlike racing games, success is measured by following traffic laws, recognising road signs, driving safely, and making correct decisions.

## 🚗 Features

### Core Features
- **Realistic Vehicle Physics**: Unity Wheel Colliders with acceleration, braking, steering, suspension, and gear system
- **Multiple Camera Views**: Third-person, cockpit, rear, and mirror views
- **Road Sign System**: Interactive signs with collision detection, metadata, and voice explanations
- **Traffic Lights**: State cycling with AI obedience and violation detection
- **AI Traffic**: Spawning system with waypoint following and route management
- **Pedestrian System**: Crossing behavior with traffic awareness
- **Driving Rules Engine**: Real-time monitoring of speed, indicators, stops, and lane discipline
- **Scoring System**: Automatic scoring with penalties and rewards
- **Practice Mode**: Hints enabled, unlimited attempts, voice guidance
- **Test Mode**: Official scoring, automatic fail conditions, comprehensive reports
- **AI Instructor**: OpenAI integration for personalized feedback and explanations

### Backend Features
- **REST API**: Laravel 12 with PostgreSQL database
- **Authentication**: Laravel Sanctum for secure API access
- **Progress Tracking**: Cloud sync for lessons, scores, and statistics
- **AI Integration**: OpenAI GPT API for driving feedback
- **Reporting**: Detailed session reports with recommendations

## 🛠️ Technology Stack

### Frontend (Unity)
- **Engine**: Unity 6 (Latest LTS)
- **Language**: C#
- **Architecture**: Event-driven with SOLID principles

### Backend
- **Framework**: Laravel 12
- **Database**: PostgreSQL
- **Authentication**: Laravel Sanctum
- **AI**: OpenAI GPT API

### Infrastructure
- **Hosting**: AWS (EC2, RDS, S3, CloudFront)
- **Source Control**: GitHub with Git Flow
- **CI/CD**: GitHub Actions

## 📋 Prerequisites

### For Unity Development
- Unity 6.0.23f1 or later
- Visual Studio 2022 or VS Code
- Git

### For Backend Development
- PHP 8.2 or later
- Composer 2.x
- PostgreSQL 14 or later
- Node.js 18+ (for asset compilation)
- Redis (for caching and queues)

### For AI Features
- OpenAI API Key

## 🚀 Installation

### 1. Clone the Repository

```bash
git clone https://github.com/your-username/DriveSmart.git
cd DriveSmart
```

### 2. Backend Setup

```bash
cd backend

# Install dependencies
composer install

# Copy environment file
cp .env.example .env

# Generate application key
php artisan key:generate

# Configure database in .env
# DB_CONNECTION=pgsql
# DB_HOST=127.0.0.1
# DB_PORT=5432
# DB_DATABASE=drivesmart
# DB_USERNAME=your_username
# DB_PASSWORD=your_password

# Run migrations
php artisan migrate

# Seed database with lessons
php artisan db:seed --class=LessonSeeder

# Start development server
php artisan serve
```

The API will be available at `http://localhost:8000`

### 3. Unity Project Setup

1. Open Unity Hub
2. Add the project: `UnityProject` folder
3. Open the project in Unity 6
4. Unity will automatically restore packages

### 4. Configure OpenAI (Optional)

Add your OpenAI API key to the backend `.env` file:

```
OPENAI_API_KEY=your_api_key_here
OPENAI_ORGANIZATION=your_org_id
OPENAI_MODEL=gpt-4
```

## 🎮 Usage

### Starting the Game

1. Open the Unity project
2. Open the `Dashboard` scene
3. Press Play in Unity
4. Register or login (backend must be running)

### Vehicle Controls

| Key | Action |
|-----|--------|
| W | Accelerate |
| S | Brake |
| A | Turn Left |
| D | Turn Right |
| Space | Handbrake |
| R | Reverse Gear |
| C | Switch Camera View |
| H | Horn |
| Left/Right Arrow | Indicators |
| Escape | Pause |

### Camera Views

Press `C` to cycle through:
- Third Person (default)
- Cockpit View
- Rear Camera
- Mirror View

### Game Modes

#### Practice Mode
- Hints enabled
- Voice guidance
- Unlimited attempts
- No pass/fail
- Restart anytime

#### Test Mode
- No hints
- Official scoring
- Automatic fail conditions
- Pass mark: 80%
- Detailed report

## 📁 Project Structure

### Unity Project

```
UnityProject/
├── Assets/
│   ├── Scenes/
│   │   ├── Residential.unity
│   │   ├── City.unity
│   │   └── Lessons/
│   ├── Scripts/
│   │   ├── Vehicle/          # Vehicle controller and camera
│   │   ├── Traffic/          # AI traffic and pedestrians
│   │   ├── UI/               # HUD, menus, reports
│   │   ├── Scoring/          # Scoring engine and rules
│   │   ├── RoadSigns/        # Signs and traffic lights
│   │   ├── Lessons/          # Lesson management
│   │   ├── AI/               # AI integration
│   │   ├── Audio/            # Audio management
│   │   └── Managers/         # Game managers
│   ├── Prefabs/
│   │   ├── Cars/
│   │   ├── RoadSigns/
│   │   ├── TrafficLights/
│   │   └── Pedestrians/
│   ├── Materials/
│   ├── Audio/
│   └── Animations/
├── Packages/
└── ProjectSettings/
```

### Backend Project

```
backend/
├── app/
│   ├── Http/
│   │   ├── Controllers/
│   │   │   ├── Auth/
│   │   │   ├── LessonController.php
│   │   │   ├── SessionController.php
│   │   │   ├── ScoreController.php
│   │   │   ├── ReportController.php
│   │   │   ├── AIController.php
│   │   │   └── UserController.php
│   │   ├── Middleware/
│   │   └── Requests/
│   ├── Models/
│   │   ├── User.php
│   │   ├── Lesson.php
│   │   ├── DrivingSession.php
│   │   ├── DrivingEvent.php
│   │   ├── Score.php
│   │   └── Report.php
│   └── Services/
├── database/
│   ├── migrations/
│   └── seeders/
├── routes/
│   └── api.php
└── config/
    └── openai.php
```

## 🔌 API Endpoints

### Authentication
- `POST /api/register` - Register new user
- `POST /api/login` - Login user
- `POST /api/logout` - Logout user
- `POST /api/forgot-password` - Request password reset

### Lessons
- `GET /api/lessons` - List all lessons
- `GET /api/lessons/{id}` - Get specific lesson

### Sessions
- `POST /api/session/start` - Start driving session
- `POST /api/session/end` - End driving session
- `GET /api/session/{id}` - Get session details
- `GET /api/sessions` - List user's sessions

### Scoring
- `POST /api/score` - Submit score
- `GET /api/score/{sessionId}` - Get session score

### Reports
- `GET /api/report/{id}` - Get specific report
- `GET /api/reports` - List user's reports

### AI
- `POST /api/ai/explain` - Get AI explanation for events
- `POST /api/ai/feedback` - Get detailed AI feedback

### User
- `GET /api/profile` - Get user profile
- `PUT /api/profile` - Update user profile
- `GET /api/statistics` - Get user statistics

## 🧪 Testing

### Backend Tests

```bash
cd backend
vendor/bin/phpunit
```

### Unity Tests

Unity tests can be run through the Unity Test Runner:
1. Open Unity
2. Window > General > Test Runner
3. Run All

## 🚢 Deployment

### Backend Deployment

1. Configure AWS credentials
2. Set up RDS PostgreSQL instance
3. Configure S3 for file storage
4. Set up CloudFront CDN
5. Deploy to EC2:
   ```bash
   git pull origin main
   composer install --no-dev
   php artisan migrate --force
   php artisan config:cache
   php artisan route:cache
   ```

### Unity Build

1. File > Build Settings
2. Select target platform
3. Click Build
4. Distribute built executable

## 📊 Database Schema

### Tables
- `users` - User accounts and progress
- `lessons` - Lesson definitions
- `driving_sessions` - Driving session records
- `driving_events` - Individual driving events
- `scores` - Session scores
- `reports` - Session reports with AI feedback
- `personal_access_tokens` - API authentication tokens

## 🎯 Development Workflow

### Git Flow Branching Strategy

- `main` - Production-ready code
- `develop` - Integration branch for features
- `feature/*` - New features
- `release/*` - Release preparation
- `hotfix/*` - Emergency fixes

### Creating a Feature Branch

```bash
git checkout develop
git pull origin develop
git checkout -b feature/your-feature-name
```

### Committing Changes

```bash
git add .
git commit -m "feat: add your feature description"
git push origin feature/your-feature-name
```

## 🔧 Configuration

### Driving Side

Configure left-hand or right-hand driving in:
- Unity: `GameManager` inspector
- Backend: User profile `driving_side` field

### Speed Limits

Adjust in:
- Unity: `DrivingRulesEngine` inspector
- Backend: Lesson configuration

### Scoring

Modify in:
- Unity: `ScoringManager` inspector
- Backend: Score calculation in controllers

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Write tests
5. Submit a pull request

### Coding Standards

- **C#**: Follow Microsoft naming conventions
- **PHP**: Follow PSR-12 standards
- **Unity**: Use SOLID principles, event-driven architecture
- **Documentation**: Document all public classes and methods

## 📝 Roadmap

### Phase 2 (Future)
- Multiplayer support
- VR integration
- Advanced weather system
- Parking lessons
- Road sign quiz
- Replay system
- Achievements
- Controller support (gamepad, steering wheel)

### Phase 3 (Future)
- Licensing authority integrations
- Mobile versions
- Additional jurisdictions
- Advanced AI behaviors
- Real-time multiplayer races

## 📄 License

MIT License - see LICENSE file for details

## 👥 Team

- Development Team
- Design Team
- QA Team

## 📞 Support

For issues and questions:
- GitHub Issues: https://github.com/your-username/DriveSmart/issues
- Email: support@drivesmart.com

## 🙏 Acknowledgments

- Unity Technologies for the game engine
- Laravel for the backend framework
- OpenAI for AI capabilities
- The open-source community

---

**DriveSmart - Learn to drive safely, virtually.**
