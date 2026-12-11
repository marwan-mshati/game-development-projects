// Fill out your copyright notice in the Description page of Project Settings.

#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Actor.h"
#include "TheLight.generated.h"

UCLASS()
class  ATheLight : public AActor
{
	GENERATED_BODY()

public:
	ATheLight();

protected:
	virtual void BeginPlay() override;

public:
	virtual void Tick(float DeltaTime) override;
	UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Learning About Specifiers")
	float ActorLifetime;
	UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Learning About Specifiers")
	int32 ActorLevel;
	UFUNCTION(BlueprintCallable)
	void CheckLifetime();
	UFUNCTION(BlueprintImplementableEvent, BlueprintCallable)
	void PrintLevel();
	UPROPERTY(VisibleAnywhere, BlueprintReadWrite, Category = "Mesh Component")
	class UStaticMeshComponent* CourseActorMesh;

	UPROPERTY(VisibleAnywhere, BlueprintReadWrite, Category = "Light Component")
	class UPointLightComponent* LightComponent;

	UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Light Component")
	float ActivationDistance = 200.f;

	APawn* PlayerPawn;
};
