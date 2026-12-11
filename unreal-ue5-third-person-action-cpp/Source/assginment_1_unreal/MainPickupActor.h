// Fill out your copyright notice in the Description page of Project Settings.

#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Actor.h"
#include "MainPickupActor.generated.h"

UCLASS()
class ASSGINMENT_1_UNREAL_API AMainPickupActor : public AActor
{
    GENERATED_BODY()

public:
    AMainPickupActor();

protected:
    virtual void BeginPlay() override;

    UFUNCTION()
    virtual void OnOverlap(
        UPrimitiveComponent* OverlappedComp,
        AActor* OtherActor,
        UPrimitiveComponent* OtherComp,
        int32 OtherBodyIndex,
        bool bFromSweep,
        const FHitResult& SweepResult);

    UPROPERTY(EditAnywhere, Category = "Pickup|Lifetime")
    float LifeSpanSeconds = 10.f;

    UPROPERTY(VisibleAnywhere)
    class UStaticMeshComponent* MeshComp;

    UPROPERTY(VisibleAnywhere)
    class UBoxComponent* BoxComp;
};
