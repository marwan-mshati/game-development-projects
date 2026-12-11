#include "ScaleUpClass.h"
#include "TheCharacter.h"

AScaleUpClass::AScaleUpClass()
{
    PrimaryActorTick.bCanEverTick = true;
}

void AScaleUpClass::Tick(float DeltaTime)
{
    Super::Tick(DeltaTime);

    RunningTime += DeltaTime * FloatSpeed;

    FVector Location = GetActorLocation();
    Location.Z += FMath::Sin(RunningTime) * FloatAmplitude * DeltaTime;
    SetActorLocation(Location);
}

void AScaleUpClass::OnOverlap(UPrimitiveComponent* OverlappedComp, AActor* OtherActor,
    UPrimitiveComponent* OtherComp, int32 BodyIndex,
    bool bFromSweep, const FHitResult& Sweep)
{
    if (OtherActor && OtherActor != this)
    {
        if (ATheCharacter* Player = Cast<ATheCharacter>(OtherActor))
        {
            FVector NewScale = Player->GetActorScale3D() * ScaleFactor;
            Player->SetActorScale3D(NewScale);

            Destroy();
        }
    }
}
