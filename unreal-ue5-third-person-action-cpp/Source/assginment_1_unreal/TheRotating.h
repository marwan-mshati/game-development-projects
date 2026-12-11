// Fill out your copyright notice in the Description page of Project Settings.

#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Actor.h"
#include "TheRotating.generated.h"

UCLASS()
class  ATheRotating : public AActor
{
	GENERATED_BODY()

public:
	ATheRotating();

protected:
	virtual void BeginPlay() override;

public:
	virtual void Tick(float DeltaTime) override;
	UPROPERTY(EditAnywhere, Category = "Rotation")
	float RotationSpeed = 90.0f;

	UPROPERTY(EditAnywhere, Category = "Material")
	UMaterialInterface* Material1;

	UPROPERTY(EditAnywhere, Category = "Material")
	UMaterialInterface* Material2;

	UPROPERTY(VisibleAnywhere)
	UStaticMeshComponent* Mesh;

	int RotationAngle = 0;
	int TotalRotations = 0;
};
