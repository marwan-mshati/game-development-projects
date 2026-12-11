#pragma once

#include "CoreMinimal.h"
#include "MainPickupActor.h"
#include "ScaleUpClass.generated.h"

UCLASS()
class ASSGINMENT_1_UNREAL_API AScaleUpClass : public AMainPickupActor
{
    GENERATED_BODY()

public:
    AScaleUpClass();

    virtual void Tick(float DeltaTime) override;

protected:
    virtual void OnOverlap(
        UPrimitiveComponent* OverlappedComp,
        AActor* OtherActor,
        UPrimitiveComponent* OtherComp,
        int32 BodyIndex,
        bool bFromSweep,
        const FHitResult& Sweep) override;

    UPROPERTY(EditAnywhere, Category = "Float")
    float FloatAmplitude = 20.f;

    UPROPERTY(EditAnywhere, Category = "Float")
    float FloatSpeed = 2.f;

    UPROPERTY(EditAnywhere, Category = "Effects")
    float ScaleFactor = 1.2f;

private:
    float RunningTime = 0.f;
};
