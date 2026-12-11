#include "SpeedUpClass.h"
#include "TheCharacter.h"
#include "GameFramework/CharacterMovementComponent.h"


ASpeedUpClass::ASpeedUpClass()
{
    PrimaryActorTick.bCanEverTick = true;
}

void ASpeedUpClass::Tick(float DeltaTime)
{
    Super::Tick(DeltaTime);

    // Spin the pickup around its Z axis
    AddActorLocalRotation(FRotator(0.f, RotationSpeed * DeltaTime, 0.f));
}

void ASpeedUpClass::OnOverlap(UPrimitiveComponent* OverlappedComp, AActor* OtherActor,
    UPrimitiveComponent* OtherComp, int32 BodyIndex,
    bool bFromSweep, const FHitResult& Sweep)
{
    if (ATheCharacter* Player = Cast<ATheCharacter>(OtherActor))
    {
        // Modify the NormalSpeed variable and apply it
        Player->NormalSpeed += SpeedDelta;
        Player->GetCharacterMovement()->MaxWalkSpeed = Player->NormalSpeed;

        UE_LOG(LogTemp, Log, TEXT("New NormalSpeed: %f"), Player->NormalSpeed);
        GEngine->AddOnScreenDebugMessage(-1, 5.f, FColor::Green, TEXT("New speed = 400"));

        Destroy(); // Remove pickup after use
    }
}
