#pragma once

#include "CoreMinimal.h"
#include "MainPickupActor.h"
#include "HealthPickupClass.generated.h"

UCLASS()
class ASSGINMENT_1_UNREAL_API AHealthPickupClass : public AMainPickupActor
{
    GENERATED_BODY()

public:
    AHealthPickupClass();

    virtual void Tick(float DeltaTime) override;

protected:
    virtual void OnOverlap(
        UPrimitiveComponent* OverlappedComp,
        AActor* OtherActor,
        UPrimitiveComponent* OtherComp,
        int32 BodyIndex,
        bool bFromSweep,
        const FHitResult& Sweep) override;

    UPROPERTY(EditAnywhere, Category = "Effects")
    float HealAmount = 25.f;

    UPROPERTY(EditAnywhere, Category = "Rotation")
    float RotationSpeed = 90.f;
};
