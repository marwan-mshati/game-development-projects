#include "Enemy.h"

#include "TheCharacter.h"
#include "BehaviorTree/BlackboardComponent.h"
#include "Components/SphereComponent.h"
#include "NavigationSystem.h"
#include "DrawDebugHelpers.h"
#include "NavigationPath.h"

// Sets default values
AEnemy::AEnemy()
{
    PrimaryActorTick.bCanEverTick = true;

    Agrosphere = CreateDefaultSubobject<USphereComponent>(TEXT("Agrosphere"));
    Agrosphere->SetupAttachment(GetRootComponent());

    AttackSphere = CreateDefaultSubobject<USphereComponent>(TEXT("AttackSphere"));
    AttackSphere->SetupAttachment(GetRootComponent());
}

// Called when the game starts or when spawned
void AEnemy::BeginPlay()
{
    Super::BeginPlay();
    FVector Location = GetActorLocation();


    Agrosphere->OnComponentBeginOverlap.AddDynamic(this, &AEnemy::AgrosphereBeginOverlap);
    Agrosphere->OnComponentEndOverlap.AddDynamic(this, &AEnemy::AgrosphereEndOverlap);
    AttackSphere->OnComponentBeginOverlap.AddDynamic(this, &AEnemy::AttackSphereBeginOverlap);
    AttackSphere->OnComponentEndOverlap.AddDynamic(this, &AEnemy::AttackSphereEndOverlap);
}

// Called every frame
void AEnemy::Tick(float DeltaTime)
{
    Super::Tick(DeltaTime);
    UpdatePath();
}

// Called to bind functionality to input
void AEnemy::SetupPlayerInputComponent(UInputComponent* PlayerInputComponent)
{
    Super::SetupPlayerInputComponent(PlayerInputComponent);
}

void AEnemy::AgrosphereBeginOverlap(UPrimitiveComponent* OverlappedComponent, AActor* OtherActor, UPrimitiveComponent* OtherComp,
    int32 OtherBodyIndex, bool bFromSweep, const FHitResult& SweepResult)
{
    UE_LOG(LogTemp, Warning, TEXT("Agrosphere Overlap"));

    if (OtherActor)
    {
        ATheCharacter* Main = Cast<ATheCharacter>(OtherActor);
        if (Main)
        {

        }
    }
}

void AEnemy::AgrosphereEndOverlap(UPrimitiveComponent* OverlappedComponent, AActor* OtherActor, UPrimitiveComponent* OtherComp,
    int32 OtherBodyIndex)
{
    if (OtherActor)
    {
        
    }
}

void AEnemy::AttackSphereBeginOverlap(UPrimitiveComponent* OverlappedComponent, AActor* OtherActor, UPrimitiveComponent* OtherComp,
    int32 OtherBodyIndex, bool bFromSweep, const FHitResult& SweepResult)
{
    UE_LOG(LogTemp, Warning, TEXT("Attack Overlap"));

    if (OtherActor)
    {
        ATheCharacter* Main = Cast<ATheCharacter>(OtherActor);
        if (Main)
        {

        }
    }
}

void AEnemy::AttackSphereEndOverlap(UPrimitiveComponent* OverlappedComponent, AActor* OtherActor, UPrimitiveComponent* OtherComp,
    int32 OtherBodyIndex)
{
    if (OtherActor)
    {
        
    }
}

void AEnemy::SetIsAccelerating(bool bAccelerating)
{
    bIsAccelerating = bAccelerating;
}

void AEnemy::AttackPlayer()
{
    if (MainChar)
    {
        UE_LOG(LogTemp, Warning, TEXT("Enemy attacks player - health reduced"));
        MainChar->SetHealth(MainChar->GetHealth() - 10);
    }
}

void AEnemy::UpdatePath()
{
    if (!MainChar)
    {
        return;
    }

    UNavigationPath* NavPath = UNavigationSystemV1::FindPathToActorSynchronously(
        GetWorld(),
        GetActorLocation(),
        MainChar
    );

    if (NavPath && NavPath->PathPoints.Num() > 0)
    {
        const float SphereRadius = 25.f;
        const int32 SphereSegments = 12;
        for (const FVector& PathPoint : NavPath->PathPoints)
        {
            DrawDebugSphere(
                GetWorld(),
                PathPoint,
                SphereRadius,
                SphereSegments,
                FColor::Green,
                false,
                -1.f,
                0
            );
        }
    }
}

void AEnemy::SetHealth(float NewHealth)
{
    Health = FMath::Clamp(NewHealth, 0.f, MaxHealth);
    if (Health <= 0.f)
    {
        Destroy();
    }
}

float AEnemy::GetHealth()
{
    return Health;
}
