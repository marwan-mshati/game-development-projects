// Fill out your copyright notice in the Description page of Project Settings.


#include "TheLight.h"

#include "Components/PointLightComponent.h"
#include"Components/StaticMeshComponent.h"
#include "Kismet/GameplayStatics.h"


ATheLight::ATheLight()
{
	PrimaryActorTick.bCanEverTick = true;
	CourseActorMesh = CreateDefaultSubobject<UStaticMeshComponent>(TEXT("CourseActorMesh"));
	SetRootComponent(CourseActorMesh);

	LightComponent = CreateDefaultSubobject<UPointLightComponent>(TEXT("LightComponent"));
	LightComponent->SetupAttachment(RootComponent);
	LightComponent->SetVisibility(false);
}

void ATheLight::BeginPlay()
{
	Super::BeginPlay();

	PlayerPawn = UGameplayStatics::GetPlayerPawn(GetWorld(), 0);

}

void ATheLight::Tick(float DeltaTime)
{
	Super::Tick(DeltaTime);

	if (PlayerPawn)
	{
		float Distance = FVector::Dist(GetActorLocation(), PlayerPawn->GetActorLocation());

		if (Distance <= ActivationDistance)
		{
			LightComponent->SetVisibility(true);

		}
		else
		{
			LightComponent->SetVisibility(false);
		}
		FRotator Rotation = GetActorRotation();
		Rotation.Yaw += 45.f * DeltaTime;
		SetActorRotation(Rotation);

	}
}

void ATheLight::CheckLifetime()
{
	ActorLevel = ActorLifetime; //will convert float to int32 implicitly}
}