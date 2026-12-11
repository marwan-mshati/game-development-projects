// Fill out your copyright notice in the Description page of Project Settings.


#include "TheRotating.h"

ATheRotating::ATheRotating()
{
	PrimaryActorTick.bCanEverTick = true;

	Mesh = CreateDefaultSubobject<UStaticMeshComponent>(TEXT("Mesh"));
	RootComponent = Mesh;

}

void ATheRotating::BeginPlay()
{
	Super::BeginPlay();

}

void ATheRotating::Tick(float DeltaTime)
{
	Super::Tick(DeltaTime);

	FRotator Rotation = GetActorRotation();
	Rotation.Yaw += RotationSpeed * DeltaTime;
	SetActorRotation(Rotation);

	RotationAngle += FMath::Abs(RotationSpeed * DeltaTime);
	if (RotationAngle >= 360.0f) 
	{
		TotalRotations++; 
		RotationAngle = 0;
		UE_LOG(LogTemp, Warning, TEXT("Rotations, %d"), TotalRotations);
		if (TotalRotations % 10 == 0 && Mesh && Material1 && Material2)
		{
			Mesh->SetMaterial(0, (TotalRotations / 10) % 2 == 0 ? Material1 : Material2);
		}
	}
}

