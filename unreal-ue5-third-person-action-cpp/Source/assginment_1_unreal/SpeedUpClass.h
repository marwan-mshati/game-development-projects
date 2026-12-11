#pragma once

#include "CoreMinimal.h"
#include "MainPickupActor.h"
#include "SpeedUpClass.generated.h"

UCLASS()
class ASSGINMENT_1_UNREAL_API ASpeedUpClass : public AMainPickupActor
{
    GENERATED_BODY()

public:
    ASpeedUpClass();

    virtual void Tick(float DeltaTime) override;

protected:
    virtual void OnOverlap(
        UPrimitiveComponent* OverlappedComp,
        AActor* OtherActor,
        UPrimitiveComponent* OtherComp,
        int32 BodyIndex,
        bool bFromSweep,
        const FHitResult& Sweep) override;

    // Rotation speed for spinning effect
    UPROPERTY(EditAnywhere, Category = "Rotation")
    float RotationSpeed = 90.f;

    // How much to increase the character's speed
    UPROPERTY(EditAnywhere, Category = "Effects")
    float SpeedDelta = 200.f;
};
