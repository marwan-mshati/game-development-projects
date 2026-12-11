// Fill out your copyright notice in the Description page of Project Settings.

#include "MainPickupActor.h"
#include "Components/BoxComponent.h"
#include "Components/StaticMeshComponent.h"
#include "GameFramework/Actor.h"

// Sets default values
AMainPickupActor::AMainPickupActor()
{
    PrimaryActorTick.bCanEverTick = false;

    MeshComp = CreateDefaultSubobject<UStaticMeshComponent>(TEXT("MeshComp"));
    SetRootComponent(MeshComp);

    BoxComp = CreateDefaultSubobject<UBoxComponent>(TEXT("BoxComp"));
    BoxComp->SetupAttachment(MeshComp);
    BoxComp->SetCollisionProfileName(TEXT("OverlapAll"));
    BoxComp->SetGenerateOverlapEvents(true);
}

// Called when the game starts or when spawned
void AMainPickupActor::BeginPlay()
{
    Super::BeginPlay();

    BoxComp->OnComponentBeginOverlap.AddDynamic(this, &AMainPickupActor::OnOverlap);
    SetLifeSpan(LifeSpanSeconds);
}

void AMainPickupActor::OnOverlap(
    UPrimitiveComponent* OverlappedComp,
    AActor* OtherActor,
    UPrimitiveComponent* OtherComp,
    int32 OtherBodyIndex,
    bool bFromSweep,
    const FHitResult& SweepResult)
{
    if (OtherActor && OtherActor != this)
    {
        // You could add logic here like healing the player, giving ammo, etc.
        Destroy(); // Destroy the pickup on overlap
    }
}
